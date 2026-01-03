
namespace Syn.PerformanceEvaluation.Entities
{
    public class AssessmentDTO
    {
        public Guid Assessmentid { get; set; }
        public Guid Employeeid { get; set; }
        public string? Assessmentyear { get; set; }
        public string? Assessmentperiod { get; set; }
        public string? Assessmentquarter { get; set; }
        public string? Assessmentstatus { get; set; }
        public int? Overallrating { get; set; }
        public List<AssessmentDetailsDTO>? Assessmentdetails { get; set; }
        public List<QualitativeDTO>? Assessmentqualitatives { get; set; }
        public bool Deleted { get; set; }

    }
}
