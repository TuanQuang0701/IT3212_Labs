using System;
using System.Data;

namespace Labs.BUS
{
    public static class ReportDataService
    {
        public static DataTable Get(string type, string khoa, decimal min, decimal max, int top, int semester)
        {
            if (min < 0 || max > 10 || min > max)
                throw new ArgumentException("Khoảng điểm không hợp lệ.");
            if (top < 1 || top > 10000 || semester < 1 || semester > 3)
                throw new ArgumentException("Top từ 1 đến 10000, học kỳ từ 1 đến 3.");
            return Labs.DAL.ReportRepository.Get(type, khoa, min, max, top, semester);
        }
    }
}
