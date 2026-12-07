using System;
using Telegram.Bot;
using Telegram.Bot.Args;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;
using Telegram.Bot.Types.InputFiles;
using Telegram.Bot.Types.ReplyMarkups;

namespace _DefBot
{
    internal class Program
    {
        private static string tok = "YOUR_TELEGRAM_BOT_TOKEN";
        private static TelegramBotClient client;
        private static string lastMess = "";
        private static DateTime date = DateTime.Now;
        private static string[] weekDays = { "Понедельник", "Вторник", "Среда", "Четверг", "Пятница", "Суббота"};

        [Obsolete]
        static void Main(string[] args)
        {
            client = new TelegramBotClient(tok);
            client.StartReceiving();
            client.OnMessage += OnMessageHandler;
            client.OnCallbackQuery += OnCallbackHandler;
            Console.ReadLine();
            client.StopReceiving();
        }

        [Obsolete]
        private static async void OnMessageHandler(object? sender, MessageEventArgs e)
        {
            var mess = e.Message;
            string messtxt = "";
            if (mess.Text != null) messtxt = mess.Text.ToLower();

            string[] lm = lastMess.Split('-');
            string[] cm = messtxt.Split('-');

            if (lm.Length == 2 && lm[0].Split('.')[0] == "lms")
                await PhotoSave(mess, lm[0], lm[1]);

            else if (lm.Length == 2 && lm[0].Split('.')[0] == "files")
                await FilesSave(mess, lm[0], lm[1]);

            try
            {
                if (mess.Text != null)
                {
                    var keyboard = new ReplyKeyboardMarkup(new[]
                    {
                        new KeyboardButton[] { "Deadlines", "LMS", "Files" },
                        new KeyboardButton[] { "Determinant" }
                    })
                    {
                        ResizeKeyboard = true,
                        OneTimeKeyboard = false
                    };
                    if (messtxt == "/start")
                        await client.SendTextMessageAsync(mess.Chat.Id,
                            "▶Не удалять данное сообщение! Кнопки снизу пропадут, если удалили - введите \"/start\"", replyMarkup: keyboard);

                    else if (messtxt[0] == '*')
                    {
                        string uns = "";
                        if (96 < messtxt[1] && messtxt[1] < 123)
                        {
                            string[] lToCh = System.IO.File.ReadAllLines("glossaryen.txt");
                            for (int i = 0; i < lToCh.Length; i++)
                                if (Check(Cut(messtxt, 1, messtxt.Length), lToCh[i]))
                                    uns += lToCh[i] + "\n";
                            await client.SendTextMessageAsync(mess.Chat.Id, uns);
                        }
                        else
                        {
                            string[] lToCh = System.IO.File.ReadAllLines("glossaryru.txt");
                            for (int i = 0; i < lToCh.Length; i++)
                                if (Check(Cut(messtxt, 1, messtxt.Length), lToCh[i]))
                                    uns += lToCh[i] + "\n";
                            await client.SendTextMessageAsync(mess.Chat.Id, uns);
                        }
                    }

                    else if (cm[0].Split('.')[0] == "lms" && cm[0].Split('.').Length == 2)
                        await client.SendTextMessageAsync(mess.Chat.Id, "Ожидается ввод данных (фото по одной)");

                    else if (cm[0].Split('.')[0] == "files" && cm[0].Split('.').Length == 2)
                        await client.SendTextMessageAsync(mess.Chat.Id, "Ожидается ввод данных (файлы по одному)");

                    else if (messtxt == "determinant")
                        await client.SendTextMessageAsync(mess.Chat.Id, "Введите матрицу в формате в одном сообщении:\n" +
                            "последующие строки: (числа через пробел)\n\n" +
                            "▶количество чисел в строке должно равняться кол-ву столбцов матрицы\n" +
                            "▶количество строк соответственно кол-ву строк матрицы\n" +
                            "▶cтроки разделять через Shift+Enter, или перенос строки");

                    else if (messtxt == "/set")
                        await client.SendTextMessageAsync(mess.Chat.Id,
                            "▶Сообщение:\"Deadlines-xx.xx.xx-(данные о дедлайне)\"\n" +
                            "▶Сообщение:\"glossary-(слово)-(перевод слова)\"\n\n" +

                            "▶Сообщение:\"LMS.ORG-(номер теста, только цифра)\"\n" +
                            "▶Сообщение:\"LMS.OCG-(номер теста, только цифра)\"\n" +
                            "▶Сообщение:\"LMS.PHY-(номер теста, только цифра)\"\n" +
                            "▶Сообщение:\"LMS.MATH-(номер теста, только цифра)\"\n\n" +

                            "▶Сообщение:\"Files.Labs-(название предмета из списка)\"\n" +
                            "▶Сообщение:\"Files.Programms-(название программы)\"\n" +
                            "▶Сообщение:\"Files.Notes-(название предмета из списка)\"\n\n" +
                            "▶Прилагаемый список предметов: \"ОРГ\", \"ОЦГ\", \"Инфо\", \"БЖД\", \"Физика\", \"История\"");

                    else if (messtxt == "deadlines")
                    {
                        var inlineKeyboard = new InlineKeyboardMarkup(new[]
                        {
                                InlineKeyboardButton.WithCallbackData("Пн", "/Mo"),
                                InlineKeyboardButton.WithCallbackData("Вт", "/Tu"),
                                InlineKeyboardButton.WithCallbackData("Ср", "/We"),
                                InlineKeyboardButton.WithCallbackData("Чт", "/Th"),
                                InlineKeyboardButton.WithCallbackData("Пт", "/Fr"),
                                InlineKeyboardButton.WithCallbackData("Сб", "/Sa"),
                                InlineKeyboardButton.WithCallbackData("Неделя", "/Week")
                            });
                        await client.SendTextMessageAsync(mess.Chat.Id, "Выберите день недели:", replyMarkup: inlineKeyboard);
                    }

                    else if (messtxt == "lms")
                    {
                        var inlineKeyboard = new InlineKeyboardMarkup(new[]
                        {
                            InlineKeyboardButton.WithCallbackData("ОРГ", "/lms.org"),
                            InlineKeyboardButton.WithCallbackData("ОЦГ", "/lms.ocg"),
                            InlineKeyboardButton.WithCallbackData("Физика", "/lms.phy"),
                            InlineKeyboardButton.WithCallbackData("Матеша", "/lms.math")
                        });

                        await client.SendTextMessageAsync(mess.Chat.Id, "Выберите предмет по LMS:", replyMarkup: inlineKeyboard);
                    }

                    else if (messtxt == "files")
                    {
                        var inlineKeyboard = new InlineKeyboardMarkup(new[]
                        {
                            InlineKeyboardButton.WithCallbackData("Лабы", "/files.labs"),
                            InlineKeyboardButton.WithCallbackData("Программы", "/files.programms"),
                            InlineKeyboardButton.WithCallbackData("Конспекты", "/files.notes")
                        });

                        await client.SendTextMessageAsync(mess.Chat.Id, "Выберите нужные файлы:", replyMarkup: inlineKeyboard);
                    }

                    else if (cm.Length == 3 && cm[0] == "deadlines")
                    {
                        string[] lToCh = System.IO.File.ReadAllLines("deadlines.txt");

                        int[] ilToCh = new int[lToCh.Length + 1];
                        string[] l1 = new string[lToCh.Length + 1];
                        string[] cmspl = cm[1].Split('.');
                        string pointl = "" +
                            cmspl[0][cmspl[0].Length - 2] + cmspl[0][cmspl[0].Length - 1] + "." +
                            cmspl[1][cmspl[1].Length - 2] + cmspl[1][cmspl[1].Length - 1] + "." +
                            cmspl[2][cmspl[2].Length - 2] + cmspl[2][cmspl[2].Length - 1];
                        l1[0] = pointl + "-" + cm[2];
                        ilToCh[0] = Convert.ToInt32(pointl.Split('.')[0]) + Convert.ToInt32(pointl.Split('.')[1]) * 50 + Convert.ToInt32(pointl.Split('.')[2]) * 1000;

                        for (int i = 1; i < l1.Length; i++)
                            l1[i] = lToCh[i - 1];

                        try
                        {
                            StreamWriter sw = new StreamWriter("deadlines.txt");
                            for (int i = 1; i < l1.Length; i++)
                            {
                                string[] gl = l1[i].Split('-');
                                string[] gmd = gl[0].Split('.');
                                ilToCh[i] = Convert.ToInt32(gmd[0]) + Convert.ToInt32(gmd[1]) * 50 + Convert.ToInt32(gmd[2]) * 1000;
                                if (ilToCh[i] < ilToCh[i - 1])
                                {
                                    int b1 = ilToCh[i];
                                    ilToCh[i] = ilToCh[i - 1];
                                    ilToCh[i - 1] = b1;
                                    string b2 = l1[i];
                                    l1[i] = l1[i - 1];
                                    l1[i - 1] = b2;
                                }
                                sw.WriteLine(l1[i - 1]);
                            }
                            sw.WriteLine(l1[l1.Length - 1]);

                            sw.Close();
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine("Ошибка с файлом Deadlines: " + ex.Message);
                        }
                        await client.SendTextMessageAsync(mess.Chat.Id, "Данные успешно сохранены");
                    }

                    else if (cm.Length == 3 && cm[0] == "glossary")
                    {
                        string ruword = "";
                        string enword = "";
                        if (96 < cm[1][0] && cm[1][0] < 123)
                        {
                            enword = cm[1];
                            ruword = cm[2];
                        }
                        else
                        {
                            ruword = cm[1];
                            enword = cm[2];
                        }

                        string[] lToChRu = System.IO.File.ReadAllLines("glossaryru.txt");
                        string[] lToChEn = System.IO.File.ReadAllLines("glossaryen.txt");
                        string[] lru = new string[lToChRu.Length + 1];
                        string[] len = new string[lToChEn.Length + 1];

                        bool flag = false;
                        for (int i = 0; i < lToChRu.Length + 1; i++)
                        {
                            if (flag) lru[i] = lToChRu[i - 1];
                            else if (i == lToChRu.Length)
                            {
                                lru[i] = ruword + "-" + enword;
                                break;
                            }
                            else
                            {
                                if (lToChRu[i].Split('-')[0][0] < ruword[0])
                                    lru[i] = lToChRu[i];
                                else
                                {
                                    if (lToChRu[i].Split('-')[0][0] == ruword[0] && lToChRu[i].Split('-')[0][1] < ruword[1])
                                        lru[i] = lToChRu[i];
                                    else
                                    {
                                        lru[i] = ruword + "-" + enword;
                                        flag = true;
                                    }
                                }
                            }
                        }

                        flag = false;
                        for (int i = 0; i < lToChEn.Length + 1; i++)
                        {
                            if (flag) len[i] = lToChEn[i - 1];
                            else if (i == lToChEn.Length)
                            {
                                len[i] = enword + "-" + ruword;
                                break;
                            }
                            else
                            {
                                if (lToChEn[i].Split('-')[0][0] < enword[0])
                                    len[i] = lToChEn[i];
                                else
                                {
                                    if (lToChEn[0].Split('-')[0][0] == enword[0] && lToChEn[0].Split('-')[0][1] < enword[1])
                                        len[i] = lToChEn[i];
                                    else
                                    {
                                        len[i] = enword + "-" + ruword;
                                        flag = true;
                                    }
                                }
                            }
                        }

                        try
                        {
                            StreamWriter sw = new StreamWriter("glossaryru.txt");
                            for (int i = 0; i < lru.Length; i++)
                                sw.WriteLine(lru[i]);

                            sw.Close();
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine("Ошибка с файлом glossaryru: " + ex.Message);
                        }
                        try
                        {
                            StreamWriter sw = new StreamWriter("glossaryen.txt");
                            for (int i = 0; i < len.Length; i++)
                                sw.WriteLine(len[i]);

                            sw.Close();
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine("Ошибка с файлом glossaryen: " + ex.Message);
                        }
                        await client.SendTextMessageAsync(mess.Chat.Id, "Данные успешно сохранены");
                    }

                    else if (lm[0] == "determinant")
                    {
                        string[] g = messtxt.Split('\n');
                        string[] s = g[0].Split(' ');
                        float[,] mat = new float[g.Length, s.Length];
                        int a = g.Length;
                        int b = s.Length;

                        for (int i = 0; i < a; i++)
                        {
                            s = g[i].Split(' ');
                            for (int j = 0; j < b; j++)
                                mat[i, j] = Convert.ToInt32(s[j]);
                        }
                        float result = 1.0f;
                        for (int i = 0; i < a - 1; i++)
                        {
                            for (int j = i + 1; j < a; j++)
                            {
                                if (mat[i, i] != 0)
                                {
                                    float kof = mat[j, i] / mat[i, i] * -1;
                                    for (int k2 = i; k2 < b; k2++)
                                        mat[j, k2] += mat[i, k2] * kof;
                                }
                            }
                        }
                        for (int i = 0; i < a; i++)
                            result = result * mat[i, i];

                        if (a == b)
                            await client.SendTextMessageAsync(mess.Chat.Id, $"Детерминант: {Convert.ToDouble(Convert.ToInt32(result * 100)) / 100}");
                        string matric = "";
                        for (int i = 0; i < a; i++)
                        {
                            for (int j = 0; j < b; j++)
                                matric += $"|{Convert.ToDouble(Convert.ToInt32(mat[i, j] * 100)) / 100,-5}";
                            matric += "|\n";
                        }
                        matric = "Гауссова_матрица:\n" + matric;
                        matric = $"```{matric}```";
                        await client.SendTextMessageAsync(mess.Chat.Id, matric, ParseMode.MarkdownV2);
                    }

                    else
                        await client.SendTextMessageAsync(mess.Chat.Id, "Запрос необработан, возможно вы что-то сделали не так");

                    lastMess = messtxt + "";
                }
            }
            catch (Exception exeptionMess)
            {
                Console.WriteLine($"{exeptionMess}");
                await client.SendTextMessageAsync(mess.Chat.Id, "Некорректный формат ввода. Проверьте инструкцию в /set");
            }
        }

        [Obsolete]
        private static async void OnCallbackHandler(object? sender, CallbackQueryEventArgs e)
        {
            var qwe = e.CallbackQuery;

            try
            {
                int dayofweek = (int)date.DayOfWeek;
                while (dayofweek != 0)
                {
                    dayofweek--;
                    date = date.AddDays(-1);
                }
                bool was = false;
                string[] l = System.IO.File.ReadAllLines("deadlines.txt");
                string unswer = "";

                if (qwe.Data == "/Mo")
                {
                    date = date.AddDays(1);
                    unswer = weekDays[0];
                    for (int i = 0; i < l.Length; i++)
                    {
                        if ($"{date.Day:d2}.{date.Month:d2}.{date.Year % 100:d2}" == l[i].Split('-')[0])
                        {
                            unswer += $"\n{l[i].Split('-')[1]}";
                            was = true;
                        }
                    }
                    if (was == false) await client.SendTextMessageAsync(qwe.Message.Chat.Id, "Дедлайнов нету");
                    else await client.SendTextMessageAsync(qwe.Message.Chat.Id, $"```{unswer}```", ParseMode.MarkdownV2);
                }
                else if (qwe.Data == "/Tu")
                {
                    date = date.AddDays(2);
                    unswer = weekDays[1];
                    for (int i = 0; i < l.Length; i++)
                    {
                        if ($"{date.Day:d2}.{date.Month:d2}.{date.Year % 100:d2}" == l[i].Split('-')[0])
                        {
                            unswer += $"\n{l[i].Split('-')[1]}";
                            was = true;
                        }
                    }
                    if (was == false) await client.SendTextMessageAsync(qwe.Message.Chat.Id, "Дедлайнов нету");
                    else await client.SendTextMessageAsync(qwe.Message.Chat.Id, $"```{unswer}```", ParseMode.MarkdownV2);
                }
                else if (qwe.Data == "/We")
                {
                    date = date.AddDays(3);
                    unswer = weekDays[2];
                    for (int i = 0; i < l.Length; i++)
                    {
                        if ($"{date.Day:d2}.{date.Month:d2}.{date.Year % 100:d2}" == l[i].Split('-')[0])
                        {
                            unswer += $"\n{l[i].Split('-')[1]}";
                            was = true;
                        }
                    }
                    if (was == false) await client.SendTextMessageAsync(qwe.Message.Chat.Id, "Дедлайнов нету");
                    else await client.SendTextMessageAsync(qwe.Message.Chat.Id, $"```{unswer}```", ParseMode.MarkdownV2);
                }
                else if (qwe.Data == "/Th")
                {
                    date = date.AddDays(4);
                    unswer = weekDays[3];
                    for (int i = 0; i < l.Length; i++)
                    {
                        if ($"{date.Day:d2}.{date.Month:d2}.{date.Year % 100:d2}" == l[i].Split('-')[0])
                        {
                            unswer += $"\n{l[i].Split('-')[1]}";
                            was = true;
                        }
                    }
                    if (was == false) await client.SendTextMessageAsync(qwe.Message.Chat.Id, "Дедлайнов нету");
                    else await client.SendTextMessageAsync(qwe.Message.Chat.Id, $"```{unswer}```", ParseMode.MarkdownV2);
                }
                else if (qwe.Data == "/Fr")
                {
                    date = date.AddDays(5);
                    unswer = weekDays[4];
                    for (int i = 0; i < l.Length; i++)
                    {
                        if ($"{date.Day:d2}.{date.Month:d2}.{date.Year % 100:d2}" == l[i].Split('-')[0])
                        {
                            unswer += $"\n{l[i].Split('-')[1]}";
                            was = true;
                        }
                    }
                    if (was == false) await client.SendTextMessageAsync(qwe.Message.Chat.Id, "Дедлайнов нету");
                    else await client.SendTextMessageAsync(qwe.Message.Chat.Id, $"```{unswer}```", ParseMode.MarkdownV2);
                }
                else if (qwe.Data == "/Sa")
                {
                    date = date.AddDays(6);
                    unswer = weekDays[5];
                    for (int i = 0; i < l.Length; i++)
                    {
                        if ($"{date.Day:d2}.{date.Month:d2}.{date.Year % 100:d2}" == l[i].Split('-')[0])
                        {
                            unswer += $"\n{l[i].Split('-')[1]}";
                            was = true;
                        }
                    }
                    if (was == false) await client.SendTextMessageAsync(qwe.Message.Chat.Id, "Дедлайнов нету");
                    else await client.SendTextMessageAsync(qwe.Message.Chat.Id, $"```{unswer}```", ParseMode.MarkdownV2);
                }
                else if (qwe.Data == "/Week")
                {
                    for (int j = 0; j < 6; j++)
                    {
                        bool wasweek = false;
                        date = date.AddDays(1);
                        unswer = weekDays[j];
                        for (int i = 0; i < l.Length; i++)
                        {
                            if ($"{date.Day:d2}.{date.Month:d2}.{date.Year % 100:d2}" == l[i].Split('-')[0])
                            {
                                unswer += $"\n{l[i].Split('-')[1]}";
                                was = true;
                                wasweek = true;
                            }
                        }
                        if (wasweek == true) await client.SendTextMessageAsync(qwe.Message.Chat.Id, $"```{unswer}```", ParseMode.MarkdownV2);
                    }
                    if (was == false) await client.SendTextMessageAsync(qwe.Message.Chat.Id, "Дедлайнов нету");
                }
                else
                {

                    string[] unswerslms =
                        {
                    "Выберите номер теста ОРГ",
                    "Выберите номер теста ОЦГ",
                    "Выберите номер теста по физике",
                    "Выберите номер теста по матеше"
                };
                    string[] lmsobjs =
                    {
                    "lms.org",
                    "lms.ocg",
                    "lms.phy",
                    "lms.math"
                };
                    int k = lmsobjs.Length;

                    InlineKeyboardMarkup[] inlineKeyboardslms = new InlineKeyboardMarkup[k];
                    string[][] dirslmsobjs = new string[k][];
                    InlineKeyboardButton[][] buttslms = new InlineKeyboardButton[k][];
                    for (int i = 0; i < k; i++)
                    {
                        dirslmsobjs[i] = Directory.GetDirectories(lmsobjs[i]);
                        buttslms[i] = new InlineKeyboardButton[dirslmsobjs[i].Length];
                        inlineKeyboardslms[i] = new InlineKeyboardMarkup(buttslms[i]);

                        for (int j = 0; j < dirslmsobjs[i].Length; j++)
                            buttslms[i][j] = InlineKeyboardButton.WithCallbackData(dirslmsobjs[i][j].Split('\\')[1], $"{lmsobjs[i]}-{dirslmsobjs[i][j].Split('\\')[1]}");
                    }

                    string[] unswersfil =
                    {
                    "Выберите группу конспектов",
                    "Выберите программу",
                    "Выберите группу лабораторных работ"
                };
                    string[] filobjs =
                    {
                    "files.notes",
                    "files.programms",
                    "files.labs"
                };
                    k = filobjs.Length;

                    InlineKeyboardMarkup[] inlineKeyboardsfil = new InlineKeyboardMarkup[k];
                    string[][] dirsfilobjs = new string[k][];
                    InlineKeyboardButton[][] buttsfil = new InlineKeyboardButton[k][];
                    for (int i = 0; i < k; i++)
                    {
                        dirsfilobjs[i] = Directory.GetDirectories(filobjs[i]);
                        buttsfil[i] = new InlineKeyboardButton[dirsfilobjs[i].Length];
                        inlineKeyboardsfil[i] = new InlineKeyboardMarkup(buttsfil[i]);

                        for (int j = 0; j < dirsfilobjs[i].Length; j++)
                            buttsfil[i][j] = InlineKeyboardButton.WithCallbackData(dirsfilobjs[i][j].Split('\\')[1], $"{filobjs[i]}-{dirsfilobjs[i][j].Split('\\')[1]}");
                    }

                    bool flag = false;
                    for (int i = 0; i < lmsobjs.Length; i++)
                    {
                        if (qwe.Data == $"/{lmsobjs[i]}")
                        {
                            await client.SendTextMessageAsync(qwe.Message.Chat.Id, unswerslms[i], replyMarkup: inlineKeyboardslms[i]);
                            flag = true;
                        }
                    }
                    for (int i = 0; i < filobjs.Length; i++)
                    {
                        if (qwe.Data == $"/{filobjs[i]}")
                        {
                            await client.SendTextMessageAsync(qwe.Message.Chat.Id, unswersfil[i], replyMarkup: inlineKeyboardsfil[i]);
                            flag = true;
                        }
                    }
                    if (!flag)
                    {
                        if (qwe.Data.Split('-')[0].Split('.')[0] == "lms")
                            await UploadPhoto(qwe.Message, qwe.Data.Split('-')[0], qwe.Data.Split('-')[1]);
                        if (qwe.Data.Split('-')[0].Split('.')[0] == "files")
                            await UploadFiles(qwe.Message, qwe.Data.Split('-')[0], qwe.Data.Split('-')[1]);
                    }
                }
            }
            catch(Exception exeptionButt)
            {
                Console.WriteLine($"{exeptionButt}");
                await client.SendTextMessageAsync(e.CallbackQuery.Message.Chat.Id, "Проблема с кнопочкой, сообщите Льву.");
            }
        }

        private static bool Check(string a, string b)
        {
            bool flag = true;
            if (a.Length > b.Length) return false;
            for (int i = 0; i < a.Length; i++)
            {
                if (a[i] != b[i])
                {
                    flag = false;
                    break;
                }
            }
            return flag;
        }
        private static string Cut(string word, int a, int b)
        {
            string newword = "";
            for (int i = a; i < b; i++)
                newword += word[i];
            return newword;
        }

        private static async Task PhotoSave(Message message, string dir1, string dir2)
        {
            if (message.Photo != null)
            {
                PhotoSize photoSize = message.Photo.Last();
                var file = await client.GetFileAsync(photoSize.FileId);
                string folderPath = $"{dir1}/{dir2}";

                if (!Directory.Exists(dir1))
                    Directory.CreateDirectory(dir1);

                if (!Directory.Exists($"{dir1}/{dir2}"))
                    Directory.CreateDirectory($"{dir1}/{dir2}");

                string filePath = Path.Combine(folderPath, $"{photoSize.FileUniqueId}.jpg");
                using (var fileStream = new FileStream(filePath, FileMode.Create))
                    await client.DownloadFileAsync(file.FilePath, fileStream);
            }
        }
        private static async Task FilesSave(Message message, string dir1, string dir2)
        {
            if (message.Document != null)
            {
                var file = await client.GetFileAsync(message.Document.FileId);
                string folderPath = $"{dir1}/{dir2}";

                if (!Directory.Exists(dir1))
                    Directory.CreateDirectory(dir1);

                if (!Directory.Exists($"{dir1}/{dir2}"))
                    Directory.CreateDirectory($"{dir1}/{dir2}");

                string filePath = Path.Combine(folderPath, message.Document.FileName);
                using (var fileStream = new FileStream(filePath, FileMode.Create))
                    await client.DownloadFileAsync(file.FilePath, fileStream);
            }
        }
        private static async Task UploadPhoto(Message message, string dir1, string dir2)
        {
            try
            {
                string folderPath = $"{dir1}/{dir2}";
                string[] photoFiles = Directory.GetFiles(folderPath, "*.jpg")
                                               .Union(Directory.GetFiles(folderPath, "*.png"))
                                               .ToArray();

                foreach (string filePath in photoFiles)
                {
                    using (var fileStream = new FileStream(filePath, FileMode.Open, FileAccess.Read))
                    {
                        await client.SendPhotoAsync(
                            message.Chat.Id,
                            new InputOnlineFile(fileStream, "ph.jpg")
                        );
                    }
                    await Task.Delay(500);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при загрузке фото: {ex.Message}");
                await client.SendTextMessageAsync(message.Chat.Id, "Произошла ошибка при отправке фотографий.");
            }
        }
        private static async Task UploadFiles(Message message, string dir1, string dir2)
        {
            try
            {
                string folderPath = $"{dir1}/{dir2}";
                string[] Files = Directory.GetFiles(folderPath, "*.zip")
                                               .Union(Directory.GetFiles(folderPath, "*.docx"))
                                               .Union(Directory.GetFiles(folderPath, "*.doc"))
                                               .Union(Directory.GetFiles(folderPath, "*.pdf"))
                                               .Union(Directory.GetFiles(folderPath, "*.pptx"))
                                               .Union(Directory.GetFiles(folderPath, "*.ppt"))
                                               .Union(Directory.GetFiles(folderPath, "*.xlsx"))
                                               .Union(Directory.GetFiles(folderPath, "*.xls"))
                                               .ToArray();

                foreach (string filePath in Files)
                {
                    using (var fileStream = new FileStream(filePath, FileMode.Open, FileAccess.Read))
                    {
                        Console.WriteLine(filePath);
                        await client.SendDocumentAsync(
                            message.Chat.Id,
                            new InputOnlineFile(fileStream, filePath.Split('\\')[1])
                        );
                    }
                    await Task.Delay(500);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при загрузке файла: {ex.Message}");
                await client.SendTextMessageAsync(message.Chat.Id, "Произошла ошибка при отправке файлов.");
            }
        }
    }
}