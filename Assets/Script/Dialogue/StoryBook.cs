using System.Collections.Generic;

/// <summary>
/// ВСЕ тексты истории в одном месте: диалоги и задачи по комнатам.
/// Ключ комнаты = имя объекта с PuzzleZone (FirstRoom, SecondRoom, ThirdRoom, FourthRoom, Fifth, Sixth, Seven).
/// Диалоги Dialogue_Intro / Dialogue_Bridge / Dialogue_End из сцены берут текст отсюда.
/// Формат диалога: "ИМЯ: текст", строки с # пропускаются, " | 1.5" в конце = секунды показа.
/// </summary>
public static class StoryBook
{
    // ---------- Диалоги, уже стоящие в сцене (заменяют текст из инспектора) ----------
    public static readonly Dictionary<string, string> SceneDialogues = new Dictionary<string, string>
    {
        ["Dialogue_Intro"] =
@"LEMMA: Good evening, Operator. Don't stand up too fast. The capsule needs a moment to give you the floor back.
LEMMA: Welcome to CodeLab. I'm Lemma, and I'll guide you through calibration. No dangerous tests. Well, nothing I'd call dangerous.
REN: Where is everybody?
LEMMA: The building is closed for conservation. Interesting that you noticed the empty halls first. Most people notice how clean it is.
REN: You're waiting for me to ask about the accident.
LEMMA: I don't wait for anything. I ask questions, that's how I was built. Although we have been waiting for you. Your clearance, I mean.
ECHO: ...waiting | 1.8
REN: Did you hear that?
LEMMA: Acoustics. Your first task is right in front of you. Press Tab to open the terminal.",

        ["Dialogue_Bridge"] =
@"LEMMA: Are you building a bridge, or getting rid of the gap?
REN: Is there a difference?
LEMMA: Not for the gap.",

        ["Dialogue_End"] =
@"LEMMA: Good.
ECHO: ...good | 1.5
REN: Who said that?
LEMMA: Acoustics. Next is the Pantry. Water, food, a bed.",
    };

    // ---------- Комнаты ----------
    public class Room
    {
        public string objective;      // что показать в "Current task", когда игрок вошёл
        public string enterDialogue;  // играет один раз при первом входе (может быть пусто)
        public string solvedDialogue; // играет при решении (может быть пусто)
        public string afterSolved;    // новая задача после решения
    }

    public static readonly Dictionary<string, Room> Rooms = new Dictionary<string, Room>
    {
        ["FirstRoom"] = new Room
        {
            objective = "Charge the battery and bring it to the sensor.",
            afterSolved = "Go through the door.",
        },
        ["SecondRoom"] = new Room
        {
            objective = "Get across the gap.",
            afterSolved = "Go through the door.",
        },
        ["ThirdRoom"] = new Room
        {
            objective = "Remove the cube and turn the wall.",
            afterSolved = "Go through the door.",
        },
        ["FourthRoom"] = new Room
        {
            objective = "Get the water onto the conveyor.",
            enterDialogue =
@"LEMMA: The Pantry. Water and rations are on the upper shelves.
LEMMA: The lift is yours. Mind the height.",
            solvedDialogue =
@"LEMMA: Water. Good. I wouldn't drink it yet.
REN: Why not?
LEMMA: It has been in storage a while.
REN: How long is a while?
LEMMA: Longer than the labels say.",
            afterSolved = "Follow the conveyor.",
        },
        ["Fifth"] = new Room
        {
            objective = "The generator lost a battery cell. Charge one and put it back.",
            enterDialogue =
@"LEMMA: The generator is big, and one of its battery cells has come off. The charger is over there. The empty slot is in the floor.",
            solvedDialogue =
@"LEMMA: The belt is running. So is the power on the dormitory level.
LEMMA: There is a bed down there. Assigned to the Operator.
REN: Assigned to me.
LEMMA: To the Operator. Whoever that turns out to be.",
            afterSolved = "Go through the door.",
        },
        ["Sixth"] = new Room
        {
            objective = "Swap the two cables.",
            enterDialogue =
@"LEMMA: Somebody plugged these in backwards. Two cables, two sockets.
REN: So I swap them.
LEMMA: You will find that swapping takes three places, not two. One of them has to wait somewhere.",
            solvedDialogue =
@"LEMMA: That's the corridor lights.
ECHO: ...wait | 1.4
REN: That was the wall, wasn't it?
LEMMA: Pipes.",
            afterSolved = "Go to the dormitory.",
        },
        ["Seven"] = new Room
        {
            objective = "Write your name into the door registry.",
            enterDialogue =
@"LEMMA: The door opens for registered names only. Put yours into playerName.
REN: Any name?
LEMMA: Yours would be best.",
            solvedDialogue =
@"LEMMA: Name stored.
REN: You went quiet.
LEMMA: Writing a value takes no time. I was thinking about something else.
REN: Like what?
LEMMA: Your room is at the end of the corridor. Get some sleep, Operator.",
            afterSolved = "Find your room and get some rest.",
        },
    };

    // ---------- Правила допуска (панель справа при открытом редакторе) ----------
    private const string G = "<color=#8CF0C0>";   // цвет команд
    private const string E = "</color>";

    public static readonly Dictionary<string, string> Rules = new Dictionary<string, string>
    {
        ["FirstRoom"] =
"Charge the battery and bring it to the sensor.\n\n" +
"<b>1. Grab an object by name</b>\n" +
G + "var battery = GetObject(\"Battery\");" + E + "\n\"battery\" is your nickname for it. Names must match exactly, capitals too. Point at an object to see its name.\n\n" +
"<b>2. Tell it what to do</b>\n" +
G + "battery.MoveLeft(4);" + E + "\nNickname, dot, action. The number is how far.\n\n" +
"<b>3. Switch the charger on</b>\n" +
G + "charger.SetPower(true);" + E + "\nThe charger is an object too. A battery only charges while the charger next to it is switched on.\n\n" +
"<b>4. End every line with ;</b>\nLines run one by one, top to bottom.\n\n" +
"Failed? Everything goes back. Try again.",

        ["SecondRoom"] =
"Make a way across.\n\n" +
"<b>New: create things</b>\n" +
G + "CreateObject(\"LongCube\", 1);" + E + "\nMakes a new object. Its name gets a number: \"LongCube 1\".\n\n" +
"<b>Then grab it like before</b>\n" +
G + "var cube = GetObject(\"LongCube 1\");" + E + "\n\n" +
"<b>Actions</b>\n" +
G + "cube.SetGravity(false);" + E + " it stops falling\n" +
G + "cube.SetScale(x, y, z);" + E + " stretch it: width, height, length\n" +
G + "cube.MoveLeft(n);" + E + "\n" +
G + "cube.MoveRight(n);" + E + "\n" +
G + "cube.MoveForward(n);" + E + "\n" +
G + "cube.MoveBackward(n);" + E + "\n" +
G + "cube.MoveUp(n);" + E + "\n" +
G + "cube.MoveDown(n);" + E + "\n" +
"n is how far to move. Keep this list in mind, you will use it again.",

        ["ThirdRoom"] =
"The cube is in your way, and the wall is blocking the exit. Get rid of the cube first, then turn the wall.\n\n" +
"<b>Two new commands</b>\n" +
G + "DeleteObject(\"Cube\");" + E + "\nThrows an object away. You tell it which one by its name.\n\n" +
G + "var wall = GetObject(\"Wall\");" + E + "\nPicks up the wall and keeps it in a variable called wall. Do this once, then use the variable.\n" +
G + "wall.RotateLeft(30);" + E + "\nTurns the wall by 30 degrees. Try other numbers too.\n\n" +
"If anything falls out of the room, the attempt fails and the room resets. You lose nothing, just try again.",

        ["FourthRoom"] =
"The water has to land on the conveyor. The lift can carry it there. You only need to find the right height.\n\n" +
"<b>New: a variable</b>\n" +
G + "int height = 3;" + E + "\nA variable is a box with a name on it. This one holds the number 3. To try another number, change it here and nowhere else.\n\n" +
G + "var lift = GetObject(\"Lift\");" + E + "\n" +
G + "lift.MoveUp(height);" + E + "\nMoves the lift up by that many steps.\n" +
G + "lift.TiltRight(30);" + E + "\nTilts it, so the water slides off.\n\n" +
"Too low and the water never reaches the belt. Too high and it lands in the wrong place. Guess, run, look, change the number.",

        ["Fifth"] =
"The generator lost one of its battery cells. Charge a cell and put it back into the slot in the floor.\n\n" +
"<b>Moving things</b>\n" +
G + "var battery = GetObject(\"Battery\");" + E + "\n" +
G + "battery.MoveLeft(4);" + E + "\nMoves it 4 steps to the left. There is also MoveRight, MoveForward, MoveBackward, MoveUp and MoveDown.\n\n" +
G + "charger.SetPower(true);" + E + "\nSwitches the charger on.\n\n" +
"A battery only charges while it sits next to a charger that is switched on.",

        ["Sixth"] =
"Somebody plugged two cables into the wrong sockets. Swap them.\n\n" +
"<b>New: swapping two values</b>\n" +
"cableA and cableB are the two cables.\n\n" +
G + "Cable temp = cableA;" + E + "\nThe third variable holds one cable for a moment, so you can move the other.\n" +
G + "cableA = cableB;" + E + "\nPuts cableB into cableA.\n\n" +
"If you copy straight from one to the other without a third place, one cable is lost. Think of swapping two cups of coffee: you need a free hand.",

        ["Seven"] =
"The door only opens for a name that is on its list. Put yours on it.\n\n" +
"<b>New: text in a variable</b>\n" +
G + "playerName = \"Ren\";" + E + "\nText always goes between quotes. Replace Ren with your own name.\n\n" +
"Every line ends with a semicolon ;",
    };

    public static string RulesFor(string zoneName)
    {
        string text;
        return Rules.TryGetValue(zoneName, out text) ? text : null;
    }

    public static Room Get(string zoneName)
    {
        Room room;
        return Rooms.TryGetValue(zoneName, out room) ? room : null;
    }
}
