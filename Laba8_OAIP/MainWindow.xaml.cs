using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Input;

namespace Laba8_OAIP
{
    public partial class MainWindow : Window
    {
        private Stack<string> monsters = new Stack<string>();
        private List<string> history = new List<string>();

        public MainWindow()
        {
            InitializeComponent();
            UpdateUI();
        }

        private void CommandBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                string cmd = CommandBox.Text.Trim();
                if (!string.IsNullOrEmpty(cmd))
                {
                    Commands(cmd);
                    CommandBox.Clear();
                }
            }
        }

        private void Commands(string cmd)
        {
            string[] parts = cmd.Split(' ');
            string command = parts[0];
            string result = "";

            try
            {
                if (command == "spawn" && parts.Length > 1)
                {
                    string name = parts[1];
                    monsters.Push(name);
                    result = $"Появился {name} (всего: {monsters.Count})";
                }
                else if (command == "attack")
                {
                    if (monsters.Count > 0)
                    {
                        string m = monsters.Pop();
                        result = $"{m} атаковал и исчез (осталось: {monsters.Count})";
                    }
                    else
                    {
                        result = "Ошибка: нет монстров";
                    }
                }
                else if (command == "top")
                {
                    if (monsters.Count > 0)
                    {
                        result = $"Следующий атакует: {monsters.Peek()}";
                    }
                    else
                    {
                        result = "Ошибка: нет монстров";
                    }
                }
                else if (command == "clear")
                {
                    int count = monsters.Count;
                    monsters.Clear();
                    result = $"Очищено {count} монстров";
                }
                else
                {
                    result = "Неизвестная команда. Доступно: spawn 'имя', attack, top, clear";
                }
            }
            catch
            {
                result = "Ошибка";
            }

            history.Add($"{cmd}");
            history.Add($"{result}");

            UpdateUI();
        }

        private void UpdateUI()
        {
            MonsterList.Items.Clear();
            if (monsters.Count == 0)
            {
                MonsterList.Items.Add("(пусто)");
            }
            else
            {
                foreach (var a in monsters)
                {
                    MonsterList.Items.Add(a);
                }
            }

            HistoryList.Items.Clear();
            int start = Math.Max(0, history.Count - 15);
            for (int i = history.Count - 1; i >= start; i--)
            {
                HistoryList.Items.Add(history[i]);
            }
        }
    }
}