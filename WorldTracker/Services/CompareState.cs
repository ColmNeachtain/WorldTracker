using WorldTracker.Models;

namespace WorldTracker.Services;

//Remembers the two countries chosen for comarision
public static class CompareState
{
    public static Country? First {  get; set; }
    public static Country? Second { get; set; }

    public static void Clear()
    {
        First = null;
        Second = null;
    }
}
