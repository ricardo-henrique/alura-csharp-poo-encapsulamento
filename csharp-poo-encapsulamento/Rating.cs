class Rating
{

    public int Grade { get; private set; }
    public string Comments { get; private set; }

    public Rating(int grade, string comments)
    {
        Grade = grade;
        Comments = comments;
    }

}