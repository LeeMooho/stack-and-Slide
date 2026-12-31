using System;
using System.Collections.Generic;
using StackSlide;

class ProgressChecks : IProgressStore {
    string data;
    bool fail;
    public string Read() => data;
    public void Write(string value, IEnumerable<int> ids) {
        if (fail) throw new Exception();
        data = value;
    }
    static void Check(bool ok) { if (!ok) throw new Exception("Progress check failed"); }
    static void Main() {
        var store = new ProgressChecks();
        var p = new Progress(store);
        var a = new Attempt(1,101) { Seconds = 60 };
        Check(a.Spawn(1,1) && !a.Spawn(1,1) && !a.Spawn(0,2));
        Check(a.Judge(0,true) && !a.Judge(0,true) && a.Score == 880 && a.Stars == 3 && a.Checks == 1);
        p.Clear(a);
        p.Clear(a);
        var b = new Attempt(2,101) { Seconds = 180 };
        b.Judge(5,false);
        b.Judge(3,false);
        Check(b.Combo == 1 && b.Spawn(2,1) && b.Combo == 0);
        Check(b.Judge(0,true) && b.Stars == 2 && b.Score == 440);
        p.Clear(b);
        Check(p.XP == 880);
        foreach (int id in new[]{102,103}) {
            var c = new Attempt(id,id) { Seconds = 550.1 };
            Check(c.Judge(0,true) && c.Score == 100 && c.Stars == 1);
            p.Clear(c);
        }
        store.fail = true;
        for (int i = 0; i < 10; i++) p.CountBlock();
        Check(p.Unsaved && p.Blocks == 10);
        store.fail = false;
        p.Save();
        p = new Progress(store);
        Check(!p.Unsaved && p.XP == 1080 && p.Badges == 63 && p.Best(101).Seconds == 60);
        store.data = "broken";
        Check(new Progress(store).Unsaved);
        Console.WriteLine("Progress checks passed");
    }
}
