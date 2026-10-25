namespace Labs.BUS
{
    public static class BackupService
    {
        public static string Backup()
        {
            return Labs.DAL.BackupRepository.Create();
        }
    }
}
