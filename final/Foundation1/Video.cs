class Video{
    private string _title;
    private string _author;
    private int _length;

    private List<Comment> _comments;

    public Video(string title, string author, int length)
    {
        _title = title;
        _author = author;
        _length = length;
        _comments = new List<Comment>();
    }

    public void DisplayVideo()
    {
       Console.WriteLine($"{_title}, {_author}, {_length}");
       Console.WriteLine($"Comments: {NumberofComments()}");
       foreach (Comment c in _comments)
        {
            c.Display();
        } 
        Console.WriteLine();
    }

    public void AddComment(string username, string comment)
    {
        Comment newComeent = new Comment(username, comment);
        _comments.Add(newComeent);

    }

    public int NumberofComments()
    {
        return _comments.Count();
    }


    
}