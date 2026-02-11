using WL;
using WLO;
using Window = WLO.Window;

namespace WoowzRecorder;

public class Program{
    public static int Main(string[] Args){
        try{
            WL.WoowzLib.Start(new WoowzLibInfo(Name: "WoowzRecorder"));
            
            WL.Input.Keyboard.OnDown += KeyCodeEvent;
            WL.Input.Keyboard.OnUp += (Key, Code) => {
                if(Key == Key.Shift){ ShiftPressed = false; }
            };
            
            while(Live){
                if(Window != null){
                    Window.Render();
                }
                
                WL.WoowzLib.Update();
            }
        }catch(Exception e){
            throw new Exception("Произошла ошибка в самом приложении!", e);
        }
        
        return 0;
    }

    /// <summary>
    /// Программа живёт?
    /// </summary>
    public static bool Live = true;

    private static bool ShiftPressed = false;
    public static bool KeyCodeEvent(Key Key, int Code){
        try{
            if(Key == Key.Shift){ ShiftPressed = true; }

            Logger.Info(Key, Code);
            
            if(ShiftPressed && WL.Input.Keyboard.KeyPressed(Key.W) && WL.Input.Keyboard.KeyPressed(Key.R)){
                if(Window == null){ CreateWindow(); }else{ Window.Destroy(); Window = null; }
                return true;
            }

            return false;
        }catch(Exception e){
            throw new Exception("Произошла ошибка при детекте клавиш!", e);
        }
    }

    public static Window? Window;
    
    public static void CreateWindow(){
        try{
            Logger.Info("Создание окна...");
            Window = new Window("WoowzRecorder");

            Window.OnClose += _ => { Window = null; };
        }catch(Exception e){
            throw new Exception("Произошла ошибка при создании окна!", e);
        }
    }
}