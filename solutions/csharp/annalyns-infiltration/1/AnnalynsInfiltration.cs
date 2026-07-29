static class QuestLogic
{
    public static bool CanFastAttack(bool knightIsAwake) => knightIsAwake ? false:true;

    public static bool CanSpy(bool knightIsAwake, bool archerIsAwake, bool prisonerIsAwake)
    {
     if((knightIsAwake == true) || (archerIsAwake == true) || (prisonerIsAwake == true))
         return true;
    else 
        return false;
    
    }

    public static bool CanSignalPrisoner(bool archerIsAwake, bool prisonerIsAwake)
    {
      if(!archerIsAwake){
          if(prisonerIsAwake)
              return true;
          else
              return false;
      }else
          return false;
    }

    public static bool CanFreePrisoner(bool knightIsAwake, bool archerIsAwake, bool prisonerIsAwake, bool petDogIsPresent)
    {
        if(petDogIsPresent){
            if(!archerIsAwake)        
                return true;
            else
                return false;
        }else{
            if(prisonerIsAwake){
                if((knightIsAwake == false) && (archerIsAwake == false))
                    return true;
                else 
                    return false;
            }else 
                return false;
        }
    }
}
