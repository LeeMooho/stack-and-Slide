using System.Collections.Generic;
using UnityEngine;

namespace StackSlide {
    public sealed class LocalStore : IProgressStore {
        const string Key = "StackSlide.Progress.v1";
        public string Read() => PlayerPrefs.GetString(Key, "");
        public void Write(string data, IEnumerable<int> cleared) {
            PlayerPrefs.SetString(Key, data);
            // Keep the existing level-selection badges working.
            foreach (int id in cleared) PlayerPrefs.SetInt(id.ToString(), 1);
            PlayerPrefs.Save();
        }
    }
}
