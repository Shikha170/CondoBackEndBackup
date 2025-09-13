namespace CondoClaims.Model.Dto
{
    public class MediaDto
    {

        public string FileName { get; set; }
        public required IFormFile Img { get; set; }

    }


}