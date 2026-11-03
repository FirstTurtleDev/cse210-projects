class Entry
{
    public string date = "";
    public string promptText = "";
    public string entryText = "";

    public string Info()
    {
        return $"{date}\n{promptText}\n{entryText}";
    }
}
