using UuViet.Enums;

namespace UuViet.Extension
{
    public static class EnumExtension
    {
        public static string GetCustomerDescription(this CustomerReportEnum? status)
        {
            return status switch
            {
                CustomerReportEnum.DaLienHe => "Đã liên hệ",
                CustomerReportEnum.ChoLienHe => "Chờ liên hệ",
                CustomerReportEnum.KhachThamKhao => "Khách tham khảo",
                CustomerReportEnum.DaChuyen => "Đã chuyển",
                _ => "Không xác định"
            };
        }
        public static string GetCustomerDescription(this CustomerReportEnum status)
        {
            return status switch
            {
                CustomerReportEnum.DaLienHe => "Đã liên hệ",
                CustomerReportEnum.ChoLienHe => "Chờ liên hệ",
                CustomerReportEnum.KhachThamKhao => "Khách tham khảo",
                CustomerReportEnum.DaChuyen => "Đã chuyển",
                _ => "Không xác định"
            };
        }

        public static string GetMajorDescription(this MajorDegreeLevelEnum? status)
        {
            return status switch
            {
                MajorDegreeLevelEnum.Bachelor => "Cử nhân",
                MajorDegreeLevelEnum.Master => "Thạc sĩ",
                MajorDegreeLevelEnum.PhD => "Tiến sĩ",
                MajorDegreeLevelEnum.Certificate => "Chứng chỉ",
                _ => "Không xác định"
            };
        }
        public static string GetContentStatusDescription(this ContentStatusEnum? status)
        {
            return status switch
            {
                ContentStatusEnum.Draft => "Bản nháp",
                ContentStatusEnum.Archived => "Ẩn",
                ContentStatusEnum.Published => "Đã xuất bản",
                _ => "Không xác định"
            };
        }
        public static string GetScholarshipTypeDescription(this ScholarshipTypeEnum? status)
        {
            return status switch
            {
                ScholarshipTypeEnum.Full => "Toàn phần ",
                ScholarshipTypeEnum.Partial => "Một phần",
                ScholarshipTypeEnum.Tuition_Only => "Chỉ học phí",
                ScholarshipTypeEnum.Living_Allowance => "Trợ cấp sinh hoạt",
                _ => "Không xác định"
            };
        }
        public static string GetPriorityDescription(this PriorityEnum? status)
        {
            return status switch
            {
                PriorityEnum.Low => "Thấp",
                PriorityEnum.Medium => "Trung bình",
                PriorityEnum.High => "Cao",
                PriorityEnum.Hot => "Hot",
                _ => "Không xác định"
            };
        }
        public static string GetActiveStatusDescription(this ActiveStatusEnum? status)
        {
            return status switch
            {
                ActiveStatusEnum.Inactive => "Dừng hoạt động",
                ActiveStatusEnum.Active => "Đang hoạt động",
                ActiveStatusEnum.Locked => "Đã bị khóa",
                ActiveStatusEnum.Deleted => "Đã bị xóa",
                _ => "Không xác định"
            };
        }
    }
}
