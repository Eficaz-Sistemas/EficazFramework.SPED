namespace EficazFramework.SPED.Schemas.NFSe.Nacional;

/// <summary>
/// Rotinas comuns de serialização dos documentos da NFS-e Nacional (mesmo comportamento de <see cref="NFSe"/>).
/// </summary>
internal static class NFSeNacionalXml
{
    internal static string Serialize(XmlSerializer serializer, object instancia)
    {
        using var memoryStream = new System.IO.MemoryStream();
        serializer.Serialize(memoryStream, instancia);
        memoryStream.Seek(0L, System.IO.SeekOrigin.Begin);
        using var streamReader = new System.IO.StreamReader(memoryStream);
        return streamReader.ReadToEnd();
    }

    internal static T Deserialize<T>(XmlSerializer serializer, string xml)
    {
        using var stringReader = new System.IO.StringReader(xml);
        using var xmlReader = XmlReader.Create(stringReader);
        return (T)serializer.Deserialize(xmlReader)!;
    }

    internal static void SaveTo(System.IO.Stream target, string xml)
    {
        if (target is null)
            throw new ArgumentException(Resources.Strings.Validation.Classes_Save_NullStreamExceptionMessage);
        using var streamWriter = new System.IO.StreamWriter(target);
        streamWriter.WriteLine(xml);
        streamWriter.Flush();
    }

    internal static async Task SaveToAsync(System.IO.Stream target, string xml)
    {
        if (target is null)
            throw new ArgumentException(Resources.Strings.Validation.Classes_Save_NullStreamExceptionMessage);
        await using var streamWriter = new System.IO.StreamWriter(target);
        await streamWriter.WriteLineAsync(xml);
        await streamWriter.FlushAsync();
    }

    internal static string Read(System.IO.Stream source, bool closeStream)
    {
        if (source is null)
            throw new ArgumentException(Resources.Strings.Validation.Classes_Load_NullStreamExceptionMessage);
        using var reader = new System.IO.StreamReader(source, leaveOpen: !closeStream);
        return reader.ReadToEnd();
    }

    internal static async Task<string> ReadAsync(System.IO.Stream source, bool closeStream)
    {
        if (source is null)
            throw new ArgumentException(Resources.Strings.Validation.Classes_Load_NullStreamExceptionMessage);
        using var reader = new System.IO.StreamReader(source, leaveOpen: !closeStream);
        return await reader.ReadToEndAsync();
    }
}
