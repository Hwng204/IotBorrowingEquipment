namespace IotBorrowing_PRN232.Core.Application.Dtos
{
    public class CreateBorrowRequestDto
    {
        public int EquipmentTypeId { get; set; }
        public List<int>? EquipmentTypeIds { get; set; }
        public List<int>? EquipmentIds { get; set; }
        public DateTime PlanReturnDate { get; set; }
        public int? ClassId { get; set; }
        public int? ResponsibleStudentId { get; set; }
    }
}
