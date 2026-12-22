namespace WorldTracker.Models
{
    //The users saved settings
    public class AppSettings
    {
        public string Theme { get; set; } = "System";
        public int DefaultSort { get; set; } = 0;
        public bool StartWithFavourites { get; set; } = false;
        public string ProfileImage { get; set; } = "";
    }
}
