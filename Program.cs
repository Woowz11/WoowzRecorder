using WLO;

namespace WoowzRecorder;

public class Program{
    public static int Main(string[] Args){
        try{
            WL.WoowzLib.Start(new WoowzLibInfo(Name: "WoowzRecorder"));

            Window W = new Window();
            W.BackgroundColor = ColorB.Gray;
            
            while(W.Alive){
                WL.System.Tick.LimitFPS(1, 120, TD => {
                    W.Render();
                });
                
                WL.Window.Update();
            }
        }catch(Exception e){
            throw new Exception("Произошла ошибка в самом приложении!", e);
        }
        
        return 0;
    }
}