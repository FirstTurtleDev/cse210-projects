class Program
{
    static void Main()
    {
        Video trailVideo = new Video("A Morning on the Ridge Trail", "Trail Notes", 425);
        trailVideo.AddComment(new Comment("Maya", "The view at the top was my favorite part."));
        trailVideo.AddComment(new Comment("Jordan", "Thanks for showing where the trail starts."));
        trailVideo.AddComment(new Comment("Leo", "I might try this hike next weekend."));

        Video breadVideo = new Video("Making a Loaf of Sandwich Bread", "Kitchen Notebook", 610);
        breadVideo.AddComment(new Comment("Avery", "The dough shaping demonstration helped."));
        breadVideo.AddComment(new Comment("Sam", "Mine came out well on the first try."));
        breadVideo.AddComment(new Comment("Riley", "How long did you wait before slicing it?"));
        breadVideo.AddComment(new Comment("Noah", "I used the recipe for rolls too."));

        Video gardenVideo = new Video("Growing Herbs on a Windowsill", "Small Space Garden", 295);
        gardenVideo.AddComment(new Comment("Iris", "My basil needed more light too."));
        gardenVideo.AddComment(new Comment("Casey", "I am going to try the mint next."));
        gardenVideo.AddComment(new Comment("Emery", "The watering tip was helpful."));

        List<Video> videos = new() { trailVideo, breadVideo, gardenVideo };

        foreach (Video video in videos)
        {
            Console.WriteLine($"Title: {video.Title}");
            Console.WriteLine($"Author: {video.Author}");
            Console.WriteLine($"Length: {video.LengthSeconds} seconds");
            Console.WriteLine($"Comments: {video.GetCommentCount()}");

            foreach (Comment comment in video.GetComments())
            {
                Console.WriteLine($"  {comment.AuthorName}: {comment.Text}");
            }

            Console.WriteLine();
        }
    }
}
