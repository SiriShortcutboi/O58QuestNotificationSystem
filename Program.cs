using System;
using System.Collections.Generic;

public class Program
{
    public static void Main()
    {
        Console.WriteLine("Welcome dude! A new quest is here with your name on it");

        QuestManager quest = new QuestManager();
        var coolUImanager = new UIManager();
			var questLog = new QuestLog();
var expMonitor = new EXPMonitor();

        
        
        quest.Enlist(questLog);
        quest.Enlist(coolUImanager);  
        quest.Enlist(expMonitor); 


        quest.Notify("Goblin Hunt");
    }
} // End of Program

public class QuestManager
{
    private List<IObserver> AncientTasks = new List<IObserver>();

    
public void Enlist(IObserver adventurer) {
AncientTasks.Add(adventurer);
}
    public void Notify(string message)
    {
        foreach (var singletask in AncientTasks)
        {
            singletask.Update(message);
        }
    }
    

}

public interface IObserver
{
    void Update(string message);
}

public class UIManager : IObserver
{
    public void Update(string message) {
        Console.WriteLine("UI Updated: " + message);
    }
}

public class QuestLog : IObserver
{
public void Update(string message)
{
Console.WriteLine("Quest Completed! New Quest started" + message);
}

}

public class EXPMonitor : IObserver
{
    public void Update(string message) {
        Console.WriteLine("XP Gained: 100 XP for " + message);
    }
}
