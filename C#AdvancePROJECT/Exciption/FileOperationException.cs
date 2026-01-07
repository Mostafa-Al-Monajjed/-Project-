namespace C_AdvancePROJECT.Exciption
{
    public class FileOperationException : Exception
    {
        public string filePath { get; }
        public FileOperationException(string v, Exception ex) { }
    }
}
