using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using SkiaSharp;

namespace SteganographyApp.Models;

public class SteganographyService
{
    // Encode a UTF-8 message into the LSB of R, G, B channels of a PNG image.
    // Layout: 32 header bits (message byte length) then N*8 data bits.
    public void Encode(string inputImagePath, string message, string outputImagePath)
    {
        using var bitmap = SKBitmap.Decode(inputImagePath)
            ?? throw new Exception("Impossible de lire l'image source.");

        byte[] messageBytes = Encoding.UTF8.GetBytes(message);
        int messageLength = messageBytes.Length;

        int requiredBits = 32 + messageLength * 8;
        int availableBits = bitmap.Width * bitmap.Height * 3;

        if (requiredBits > availableBits)
            throw new Exception(
                $"Message trop long pour cette image. " +
                $"Capacité : {availableBits / 8 - 4} octets, " +
                $"message : {messageLength} octets.");

        // Build the bit stream: 32-bit big-endian length header + message bits
        var bits = new List<int>(requiredBits);

        for (int i = 31; i >= 0; i--)
            bits.Add((messageLength >> i) & 1);

        foreach (byte b in messageBytes)
            for (int i = 7; i >= 0; i--)
                bits.Add((b >> i) & 1);

        // Write bits into a copy of the bitmap
        var newBitmap = bitmap.Copy();
        int bitIndex = 0;

        for (int y = 0; y < newBitmap.Height && bitIndex < bits.Count; y++)
        {
            for (int x = 0; x < newBitmap.Width && bitIndex < bits.Count; x++)
            {
                var pixel = newBitmap.GetPixel(x, y);
                byte r = pixel.Red, g = pixel.Green, b = pixel.Blue, a = pixel.Alpha;

                if (bitIndex < bits.Count)
                    r = (byte)((r & 0xFE) | bits[bitIndex++]);
                if (bitIndex < bits.Count)
                    g = (byte)((g & 0xFE) | bits[bitIndex++]);
                if (bitIndex < bits.Count)
                    b = (byte)((b & 0xFE) | bits[bitIndex++]);

                newBitmap.SetPixel(x, y, new SKColor(r, g, b, a));
            }
        }

        using var stream = File.Open(outputImagePath, FileMode.Create, FileAccess.Write);
        newBitmap.Encode(stream, SKEncodedImageFormat.Png, 100);
        newBitmap.Dispose();
    }

    // Decode a message previously hidden with Encode.
    public string Decode(string imagePath)
    {
        using var bitmap = SKBitmap.Decode(imagePath)
            ?? throw new Exception("Impossible de lire l'image.");

        int totalPixels = bitmap.Width * bitmap.Height;
        if (totalPixels < 11)
            throw new Exception("Image trop petite pour contenir un message.");

        // Collect enough bits to read the 32-bit length header first
        var bits = new List<int>(64);
        bool lengthRead = false;
        int messageLength = 0;
        int totalBitsNeeded = 32;
        bool done = false;

        for (int y = 0; y < bitmap.Height && !done; y++)
        {
            for (int x = 0; x < bitmap.Width && !done; x++)
            {
                var pixel = bitmap.GetPixel(x, y);
                bits.Add(pixel.Red & 1);
                bits.Add(pixel.Green & 1);
                bits.Add(pixel.Blue & 1);

                if (!lengthRead && bits.Count >= 32)
                {
                    messageLength = 0;
                    for (int i = 0; i < 32; i++)
                        messageLength = (messageLength << 1) | bits[i];

                    int maxBytes = totalPixels * 3 / 8 - 4;
                    if (messageLength <= 0 || messageLength > maxBytes)
                        throw new Exception("Aucun message caché détecté dans cette image.");

                    totalBitsNeeded = 32 + messageLength * 8;
                    lengthRead = true;
                }

                if (lengthRead && bits.Count >= totalBitsNeeded)
                    done = true;
            }
        }

        if (!lengthRead || bits.Count < totalBitsNeeded)
            throw new Exception("Impossible de lire le message : données insuffisantes.");

        byte[] messageBytes = new byte[messageLength];
        for (int i = 0; i < messageLength; i++)
        {
            byte value = 0;
            for (int j = 0; j < 8; j++)
                value = (byte)((value << 1) | bits[32 + i * 8 + j]);
            messageBytes[i] = value;
        }

        return Encoding.UTF8.GetString(messageBytes);
    }

    // Returns the maximum number of characters (UTF-8 bytes) an image can hide.
    public static int GetCapacity(string imagePath)
    {
        using var bitmap = SKBitmap.Decode(imagePath);
        if (bitmap is null) return 0;
        return bitmap.Width * bitmap.Height * 3 / 8 - 4;
    }
}