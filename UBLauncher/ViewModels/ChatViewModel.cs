using Caliburn.Micro;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using UBLauncher.Views;

namespace UBLauncher.ViewModels {

    class ChatViewModel : Caliburn.Micro.Screen {
        private string TestData = "Lorem ipsum dolor sit amet";
        private List<string> words;
        private readonly int maxword;
        private int index;

        public ChatViewModel() {
            random = new Random();
            words = TestData.Split(' ').ToList();
            maxword = words.Count - 1;

            LogEntries = new BindableCollection<LogEntryView>();
            Enumerable.Range(0, 11)
                      .ToList()
                      .ForEach(x => LogEntries.Add(GetRandomEntry()));
            var timer = new Timer {
                Interval = 1000
            };
            timer.Tick += Timer_Tick;
            timer.Start();
        }

        private void Timer_Tick(object sender, EventArgs e) {
            LogEntries.Add(GetRandomEntry());
        }

        public BindableCollection<LogEntryView> LogEntries { get; set; }

        private System.Random random;
        private void AddRandomEntry() {
            LogEntries.Add(GetRandomEntry());
        }

        private LogEntryView GetRandomEntry() {
            return new LogEntryView() {
                Index = index++,
                DateTime = DateTime.Now,
                Message = string.Join(" ", Enumerable.Range(5, random.Next(10, 15))
                                                     .Select(x => words[random.Next(0, maxword)])),
            };
        }
    }
}
