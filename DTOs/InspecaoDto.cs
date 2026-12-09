namespace MoveisMedeiros.Api.DTOs
{
    public class InspecaoDto
    {
        public int Id { get; set; }
       
        public string Observacoes { get; set; }
        public int ObraId { get; set; }

        public List<ChecklistDto> Checklist { get; set; } = new List<ChecklistDto>();

    }
}