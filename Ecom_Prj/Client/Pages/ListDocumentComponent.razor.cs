namespace Ecom_Prj.Client.Pages
{
    public partial class ListDocumentComponent
    {

        private List<Document> Documents = new List<Document>
    {
        new Document { Name = "Sample Document", Url = "https://d3qfr06490ne3j.cloudfront.net/content/Free_Test_Data_1MB_PDF.pdf", Icon = "mdi mdi-file-pdf", Description = "Description of the sample document" },

    };
        private List<Videos> videos = new List<Videos> { new Videos { VideoName = "sample bird video", VideoUrl = "https://d3qfr06490ne3j.cloudfront.net/unprocessed-videos/bird_small_animal_feathers_river_679.mp4" } };

        private string currentDocumentUrl;
        private string currentVideoUrl;
        private void LoadDocument(string url)
        {
            currentDocumentUrl = url;
        }
        private void LoadVideos(string url)
        {
            currentVideoUrl = url;
        }
    }
}
