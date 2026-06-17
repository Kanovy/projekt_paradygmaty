using System;

Console.OutputEncoding = System.Text.Encoding.UTF8;

int[,] room = new int[5, 10];
int[,] selectedSeats = new int[5, 10];

for (int i = 0; i < 3; i++)
{
    for (int j = 0; j < room.GetLength(1); j++) room[i, j] = 0;
}
for (int i = 3; i < room.GetLength(0); i++)
{
    for (int j = 0; j < room.GetLength(1); j += 2)
    {
        room[i, j] = 2;
        room[i, j + 1] = 4;
    }
}

while (true)
{
    Console.WriteLine("\n     ╭────────────────────────────────────────╮");
    Console.WriteLine("     │           E   K   R   A   N            │");
    Console.WriteLine("     ╰────────────────────────────────────────╯\n");

    for (int i = 0; i < room.GetLength(0); i++)
    {
        if (i == 3) Console.WriteLine("      ───────────────────────────────────────");

        Console.Write($" ({i + 1})  ");
        for (int j = 0; j < room.GetLength(1); j++)
        {
            int currentSeat = room[i, j];

            string seatVisual = currentSeat switch
            {
                0 => "┌─┐",
                1 => "┌X┐",
                2 => "┌─────┐",
                3 => "┌X───X┐",
                _ => null
            };

            if (seatVisual != null)
            {
                Console.Write(seatVisual);

                if (j != room.GetLength(1) - 1) Console.Write(" ");
            }

            if (currentSeat == 2 || currentSeat == 3) j++;
        }
        Console.WriteLine();
    }
    Console.WriteLine("       1   2   3   4   5   6   7   8   9   10\n");

    Console.WriteLine("=== MENU ===");
    Console.WriteLine("1. Rozpocznij rezerwację");
    Console.WriteLine("0. Wyjdź z programu");
    Console.Write("Wybierz opcję: ");
    string menuOption = Console.ReadLine();

    if (menuOption == "0") break;
    if (menuOption != "1") continue;

    for (int rz = 0; rz < 5; rz++)
    {
        for (int mj = 0; mj < 10; mj++) selectedSeats[rz, mj] = 0;
    }

    Console.Write("\nWpisz ile miejsc/biletów chcesz kupić: ");
    if (!int.TryParse(Console.ReadLine(), out int requiredTickets) || requiredTickets <= 0)
    {
        Console.WriteLine("Błędna liczba biletów!");
        continue;
    }

    int reservedInCurrentSession = 0;

    while (reservedInCurrentSession < requiredTickets)
    {
        Console.WriteLine($"\n[Pozostało biletów do wybrania: {requiredTickets - reservedInCurrentSession}]");

        Console.Write("Podaj rząd: ");
        if (!int.TryParse(Console.ReadLine(), out int targetRow) || targetRow < 1 || targetRow > 5) continue;

        Console.Write("Podaj miejsce: ");
        if (!int.TryParse(Console.ReadLine(), out int targetCol) || targetCol < 1 || targetCol > 10) continue;

        int r = targetRow - 1;
        int c = targetCol - 1;
        int seatState = room[r, c];

        if (seatState == 4)
        {
            c--;
            seatState = room[r, c];
        }

        if (seatState == 1 || seatState == 3 || selectedSeats[r, c] == 1)
        {
            Console.WriteLine("To miejsce jest już zajęte lub wybrane!");
            continue;
        }

        if (seatState == 0)
        {
            selectedSeats[r, c] = 1;
            reservedInCurrentSession += 1;
        }
        else if (seatState == 2)
        {
            if (reservedInCurrentSession + 2 <= requiredTickets)
            {
                selectedSeats[r, c] = 1;
                reservedInCurrentSession += 2;
            }
            else
            {
                Console.WriteLine("Został Ci 1 bilet, a kanapa wymaga 2 wolnych miejsc!");
                continue;
            }
        }

        Console.WriteLine("Miejsca wybrane w tej sesji:");
        for (int rz = 0; rz < 5; rz++)
        {
            for (int mj = 0; mj < 10; mj++)
            {
                if (selectedSeats[rz, mj] == 1)
                {
                    if (room[rz, mj] == 0) Console.WriteLine($"- Rząd: {rz + 1}, Miejsce: {mj + 1} (Fotel)");
                    if (room[rz, mj] == 2) Console.WriteLine($"- Rząd: {rz + 1}, Miejsca: {mj + 1}-{mj + 2} (Kanapa)");
                }
            }
        }
    }

    Console.WriteLine("\nCo chcesz zrobić z rezerwacją?");
    Console.WriteLine("1. Zatwierdź i zapisz");
    Console.WriteLine("2. Anuluj wszystko");
    Console.Write("Wybierz (1 lub 2): ");
    string endDecision = Console.ReadLine();

    if (endDecision == "1")
    {
        for (int rz = 0; rz < 5; rz++)
        {
            for (int mj = 0; mj < 10; mj++)
            {
                if (selectedSeats[rz, mj] == 1)
                {
                    if (room[rz, mj] == 0) room[rz, mj] = 1;
                    if (room[rz, mj] == 2) room[rz, mj] = 3;
                }
            }
        }
        Console.WriteLine("Rezerwacja zapisana!");
    }
    else
    {
        Console.WriteLine("Rezerwacja anulowana!");
    }
}