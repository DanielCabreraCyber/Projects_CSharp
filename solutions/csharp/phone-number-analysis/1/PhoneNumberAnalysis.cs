public static class PhoneNumber
{
    public static (bool IsNewYork, bool IsFake, string LocalNumber) Analyze(string phoneNumber) {

        bool a = phoneNumber[0..3] == "212";
        
        bool b = phoneNumber[4..7] == "555";

        string last = phoneNumber[8..];

        return (a,b,last);
    }
    public static bool IsFake((bool IsNewYork, bool IsFake, string LocalNumber) phoneNumberInfo) => phoneNumberInfo.IsFake;
}
