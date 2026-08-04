public static class CentralBank
{
    public static string DisplayDenomination(long @base, long multiplier)
    {
        try{
            long resultado = checked(@base * multiplier);
            return resultado.ToString();
        }
        catch(OverflowException){
            return "*** Too Big ***";
        }
    }

    public static string DisplayGDP(float @base, float multiplier)
    {
           float pib = @base * multiplier;
           if(float.IsInfinity(pib))
                return "*** Too Big ***";
        
           return pib.ToString();
    }

    public static string DisplayChiefEconomistSalary(decimal salaryBase, decimal multiplier)
    {
        try{
           decimal salary = salaryBase * multiplier;
           return salary.ToString();
        }
           catch
           {
               return "*** Much Too Big ***";
           }
    }
}
