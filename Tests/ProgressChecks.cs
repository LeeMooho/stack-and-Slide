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
        var a = new Attempt(1,101); a.Tick(60);
        Check(a.Spawn(1,1) && !a.Spawn(1,1) && !a.Spawn(0,2));
        Check(a.Judge(0,true) && !a.Judge(0,true) && a.Score == 880 && a.Stars == 3 && a.Checks == 1);
        a.Tick(10);
        Check(a.Seconds == 60);
        p.Clear(a);
        p.Clear(a);
        var b = new Attempt(2,101); b.Tick(180);
        b.Judge(5,false);
        b.Judge(3,false);
        Check(b.Combo == 1 && b.Spawn(2,1) && b.Combo == 0);
        Check(b.Judge(0,true) && b.Stars == 2 && b.Score == 440);
        p.Clear(b);
        Check(p.XP == 880);
        foreach (int id in new[]{102,103}) {
            var c = new Attempt(id,id); c.Tick(550.1);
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
        var verdict = new Verdict();
        verdict.Observe(0, true, false);
        verdict.Observe(64, false, true);
        verdict.Observe(128, true, true);
        Check(verdict.Total == 2 && verdict.Errors[0] == 1 && verdict.Errors[1] == 1 &&
            verdict.Errors[2] == 0 && verdict.Cells[128] == Cell.Match && verdict.Cells[129] == Cell.Empty);
        var fast = new Attempt(4,101);
        fast.Tick(0.01);
        Check(fast.Judge(0,true) && fast.Score == 998);
        var retry = new Attempt(5,101);
        retry.Tick(60.01);
        Check(retry.Judge(0,true) && retry.Stars == 2 && retry.Score == 878);
        Console.WriteLine("Progress checks passed");
    }
}
