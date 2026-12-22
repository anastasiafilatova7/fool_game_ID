using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ToolTip;

namespace fool_game_ID
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            buttonTake.Click -= buttonTake_Click;
            buttonBeaten.Click -= buttonBeaten_Click;
            buttonNewGame.Click -= buttonNewGame_Click;
            buttonTake.Click += buttonTake_Click;
            buttonBeaten.Click += buttonBeaten_Click;
            buttonNewGame.Click += buttonNewGame_Click;
            NewGame();
        }

        //8- оппонент человек.
        //2 - в руках у нас. комп. было изначально 6. 
        //4 - в игре на столе. флипкард <= максдилт:можн. сколько уже подкинули меньше или равно сколько можно было подкинуть
        List<Card> Deck = new List<Card>(); //колода
        List<Card> PLayersCards = new List<Card>();
        List<Card> ComputersCards = new List<Card>();
        //комп ходит на меня 6 крести (FlipCard) - бью 10 крести (ChopCard).
        //если ли у меня 10 или 6, смотрит в двух списках. есть - подкидываю 10 пики из ChopCard. а потом еще и 6 FlipCard
        List<Card> FlipCard = new List<Card>(); //какие карты подкидываем на стол (не отбиваемся). атакующая карта. уже лежат на столе
        List<Card> ChopCard = new List<Card>(); //отбиваемся картой
        Random random = new Random();
        int mainTrump = 0; //главная мaсть игры
        Card TrumpCard; //козырная карта
        int maxDealt = 0; //максимальное количество подкидываемых карт
        bool IsItPlayer = true; //кто сейчас ходит. тру - человек
        bool CompTakeCard = true; //берет карты или нет. тру - берет карты
        bool GameEnd = true; //завершение игры. тру - закончилась

        //колода, ее создание
        void DeckCards()
        {
            Deck.Clear();
            for (int s = 0; s < 4; s++)
            {
                for (int n = 6; n <= 14; n++)  // 6..14, туз включён
                {
                    Card card = new Card(s, n);
                    Deck.Add(card); //пики, 6, пики, 7, п8 в массив дообавляются по очереди
                }
            }
            //перемешать карты
            for (int i = Deck.Count - 1; i >= 0; i--)
            {
                int j = random.Next(i + 1); //новая позиция карты
                Card tempcard = Deck[i]; //временная карта
                Deck[i] = Deck[j];
                Deck[j] = tempcard;
            }
            TrumpCard = Deck[Deck.Count - 1]; //первая карта = козырная
            mainTrump = TrumpCard.Suit;
        }

        //раздача карт (список карт игрока, которому раздаем) и добор карт
        void PlayerAndCCards(List<Card> Card_in_Hands)
        {
            while ((Card_in_Hands.Count) < 6 && Deck.Count > 0)
            {
                int index = 0;
                Card card = Deck[index];
                Card_in_Hands.Add(card);
                Deck.RemoveAt(index);
            }
        }

        //правила: бить, подкидывать
        //можем ли побить карту
        bool CanWeBeat(Card attackingСard, Card defendingCard)
        {
            if (attackingСard == null || defendingCard == null)
            {
                return false;
            }
            if (defendingCard.Number > attackingСard.Number && defendingCard.Suit == attackingСard.Suit)
            {
                return true;
            }
            if (defendingCard.Suit == mainTrump && attackingСard.Suit != mainTrump)
            {
                return true;
            }
            return false;
        }

        //подкидываем
        bool CanWeThrowToOpponent(int number)
        {
            foreach (Card throwCard in FlipCard)
            {
                if (number == throwCard.Number)
                {
                    return true;
                }

            }

            foreach (Card throwCard in ChopCard)
            {
                if (throwCard != null && number == throwCard.Number)
                {
                    return true;
                }
            }
            return false;
        }

        //поиск неотбитой карты. поиск индекс
        int SearchIndexDel()
        {
            for (int i = 0; i < ChopCard.Count; i++)
            {
                if (ChopCard[i] == null)
                {
                    return i; //индекс непобитой
                }
            }
            return -20; //любое число. если уже побили
        }

        //логика ходьбы. анализ карт по номерам, самую меньшую сначала берет
        int LogicComp(Card card)
        {
            if (card == null)
            {
                return int.MaxValue;
            }
            if (card.Suit == mainTrump)
            {
                return card.Number + 100; //козырная теперь +100, тк может побить всех
            }
            return card.Number; //обычная карта, не козырь
        }

        //выбор карты для атаки
        Card ChooseComputerCard()
        {
            Card mincurrentCompCard = null; //в if оно же, тк карты могут вообще кончиться
            foreach (Card cardComp in ComputersCards)
            {
                if (mincurrentCompCard == null || LogicComp(cardComp) < LogicComp(mincurrentCompCard))
                {
                    mincurrentCompCard = cardComp;
                }
            }
            return mincurrentCompCard;
        }

        void ComputerStarts()
        {
            IsItPlayer = false;
            maxDealt = Math.Min(6, PLayersCards.Count);
            Card choose = ChooseComputerCard();
            if (choose != null)
            {
                ComputersCards.Remove(choose);
                FlipCard.Add(choose);
                ChopCard.Add(null); //пока человек не выбрал, чем отбиться, карта на столе (компьютера) считается непобитой
            }
            //!!!!!!!Обновить интерфейс, чтобы человек увидел ход компьютера!!!!!!!!!
            UpdateInterface();

        }

        //защита компьютера
        void ComputerDefends()
        {
            int index = SearchIndexDel();
            if (index == -20)
            {
                return;
            }
            Card currentC = null; //карты в руке
            Card flip = FlipCard[index]; //карты человека, которыми он атакует комп
            foreach (Card card in ComputersCards)
            {
                if (CanWeBeat(flip, card)) //проверяется сама карта
                {
                    if (currentC == null || LogicComp(card) < LogicComp(currentC))
                    {
                        currentC = card;
                    }
                }
            }
            if (currentC == null)
            {
                CompTakeCard = true;
                return;
            }
            ComputersCards.Remove(currentC);
            ChopCard[index] = currentC; //добавляет в чопкард
        }

        //выбор карты для подкидывания
        Card ChooseThrowCard()
        {
            if (FlipCard.Count >= maxDealt)
            {
                return null;
            }
            Card currentC = null;
            foreach (Card card in ComputersCards)
            {
                if (CanWeThrowToOpponent(card.Number))
                {
                    if (LogicComp(card) < LogicComp(currentC) || currentC == null)
                    {
                        currentC = card;
                    }
                }
            }
            return currentC;
        }

        //подкидывание карты компьютером
        void ComputerThrows()
        {
            Card card = ChooseThrowCard();
            if (card == null)
            {
                FinishRound(false); //раунд завершается
                return;
            }
            if (card != null)
            {
                ComputersCards.Remove(card);
                FlipCard.Add(card);
                ChopCard.Add(null);
                UpdateInterface();
            }
        }

        //кнопка взять
        private void buttonTake_Click(object sender, EventArgs e)
        {
            if (IsItPlayer || GameEnd) //если мы сейчас ходим - перейти к другому условию, тк  когда мы ходим, не можем забрать карты, которыми сейчас играют
            {
                return;
            }
            //if (!IsItPlayer && !GameEnd)
            //{
            Card card = ChooseThrowCard();
            while (card != null)
            {
                ComputersCards.Remove(card);
                FlipCard.Add(card);
                ChopCard.Add(null);
                card = ChooseThrowCard();
            }

            FinishRound(true);
            //если ходит комп - он подкидывает, мы можем забрать карты, если не можем отбиться
            //комп может дать доп карты
            //мы забираем карты
        }

        //выбор карты игроком
        void PlayerCardClick(Card card)
        {
            if (GameEnd == true)
            {
                return;
            }
            //если человек атакует, а комп защищается
            if (IsItPlayer)
            {
                if (FlipCard.Count >= maxDealt) //не можете еще карты подкинуть = лимит
                {
                    MessageBox.Show("Вы не можете подкинуть еще карту");
                    return;

                }
                if (FlipCard.Count > 0 && !CanWeThrowToOpponent(card.Number)) //конкретную карту сейчас подкинуть нельзя
                {
                    MessageBox.Show("Выбранную карту нельзя подкинуть");
                    return;
                }
                else
                {
                    PLayersCards.Remove(card);
                    FlipCard.Add(card);
                    ChopCard.Add(null); //отметить, что новая карта пока не побита
                    if (CompTakeCard == false)
                    {
                        ComputerDefends();
                    }
                    //ОБНОВИТЬ ИНТЕРФЕЙС
                    UpdateInterface();
                }
            }

            //если комп атакует, а человек защищается
            else
            {
                int index = SearchIndexDel();
                if (index == -20)
                {
                    return;
                }
                Card attackingComp = FlipCard[index];

                if (!CanWeBeat(attackingComp, card))
                {
                    MessageBox.Show("Выбранная карта не может побить карту оппонента");
                    return;
                }
                else
                {
                    PLayersCards.Remove(card);
                    ChopCard[index] = card;
                    ComputerThrows();
                }

            }
        }

        //комп кладет карту, подкидывает нам
        Card compDealt()
        {
            if (FlipCard.Count >= maxDealt)
            {
                return null;
            }

            Card flip = null;
            //foreach (Card card in ComputersCards)
            //{
            //    //проверить значение карт. подкидываем только те, которые уже есть по номерам
            //    //комп выкидывает, если есть возможность не козырную
            return flip;
            //}
        }

        //кнопка «Бито»
        private void buttonBeaten_Click(object sender, EventArgs e)
        {
            if (IsItPlayer && !GameEnd)
            {
                if (FlipCard.Count != 0)
                {
                    if (CompTakeCard == true)
                    {
                        FinishRound(true); //true – защищающийся забирает карты.
                    }
                    else
                    {
                        FinishRound(false); //false – защищающийся отбился, карты уходят в отбой
                    }
                }
            }
        }

        void NewGame()
        {
            PLayersCards.Clear();
            ComputersCards.Clear();
            FlipCard.Clear();
            ChopCard.Clear();
            CompTakeCard = false;
            GameEnd = false;
            DeckCards();
            PlayerAndCCards(PLayersCards);
            PlayerAndCCards(ComputersCards);
            int playersMinorTrump = 106;
            int compMinorTrump = 106; //шестерка

            foreach (Card card in PLayersCards)
            {
                if (card.Suit == mainTrump && playersMinorTrump > card.Number)
                {
                    playersMinorTrump = card.Number;
                }

            }
            foreach (Card card in ComputersCards)
            {
                if (card.Suit == mainTrump && compMinorTrump > card.Number)
                {
                    compMinorTrump = card.Number;
                }
            }


            if (playersMinorTrump < compMinorTrump)
            {
                IsItPlayer = true; //меньший козырь ходит первым
            }
            else if (playersMinorTrump > compMinorTrump)
            {
                IsItPlayer = false;
            }
            //если ни у кого нет козырей
            else
            {
                int CompNotTrump = 20; //самая меньшая. тк макс карта туз = 14
                int PlNotTrump = 20;
                foreach (Card card in ComputersCards)
                {
                    if (card.Number < CompNotTrump)
                    {
                        CompNotTrump = card.Number;
                    }
                }

                foreach (Card card in PLayersCards)
                {
                    if (card.Number < PlNotTrump)
                    {
                        PlNotTrump = card.Number;
                    }
                }

                if (PlNotTrump > CompNotTrump)
                {
                    IsItPlayer = false; //меньшая карта ходит
                }
                else if (PlNotTrump < CompNotTrump)
                {
                    IsItPlayer = true;
                }
                else
                {
                    IsItPlayer = true;
                }
            }

            if (IsItPlayer)
            {
                maxDealt = Math.Min(6, ComputersCards.Count); //карты СОПЕРНИКА
                UpdateInterface();
            }
            else
            {
                ComputerStarts();
            }
        }

        private void buttonNewGame_Click(object sender, EventArgs e)
        {
            NewGame();
        }

        void FinishRound(bool takes)
        {
            bool IsItPlayerOrCompStarts = IsItPlayer; //кто атакует в текущем раунд (пока бито не будет)

            //защищающийся забирает карты
            if (takes == true)
            {
                List<Card> cardsHand; //рука
                if (IsItPlayer)
                {
                    cardsHand = ComputersCards;
                }
                else
                {
                    cardsHand = PLayersCards;
                }

                foreach (Card card in FlipCard)
                {
                    cardsHand.Add(card);
                }

                foreach (Card card in ChopCard)
                {
                    if (card != null)
                    {
                        cardsHand.Add(card);
                    }
                }
            }
            //битые карты исчезают с экрана
            ChopCard.Clear();
            FlipCard.Clear();
            CompTakeCard = false;

            //если защищающийся отбился, ход переходит к нему
            if (takes == false)
            {
                IsItPlayer = !IsItPlayer;
            }

            if (IsItPlayerOrCompStarts)
            {
                PlayerAndCCards(PLayersCards);
                PlayerAndCCards(ComputersCards);
            }
            else
            {
                PlayerAndCCards(ComputersCards);
                PlayerAndCCards(PLayersCards);
            }

            if (CheckWinner())
            {
                UpdateInterface();
                return;
            }

            if (IsItPlayer)
            {
                maxDealt = Math.Min(6, ComputersCards.Count);
                UpdateInterface();
            }
            else
            {
                ComputerStarts();
            }
        }

        string SuitText(int suit)
        {
            if (suit == 0) return "♠";
            if (suit == 1) return "♥";
            if (suit == 2) return "♦";

            return "♣";
        }

        string CardText(Card card)
        {
            string rank = card.Number.ToString();

            if (card.Number == 11) rank = "В";
            if (card.Number == 12) rank = "Д";
            if (card.Number == 13) rank = "К";
            if (card.Number == 14) rank = "Т";

            return rank + SuitText(card.Suit);
        }

        Color CardColor(Card card)
        {
            if (card.Suit == 1 || card.Suit == 2)
            {
                return Color.DarkRed;
            }

            return Color.Black;
        }

        Label CreateTableCard(Card card, int x)
        {
            Label label = new Label();

            label.Location = new Point(x, 5);
            label.Size = new Size(74, 106);

            label.BackColor = Color.White;

            label.ForeColor = CardColor(card);

            label.Font = new Font("Georgia", 19, FontStyle.Bold);

            label.TextAlign = ContentAlignment.MiddleCenter;

            label.BorderStyle = BorderStyle.FixedSingle;

            label.Text = CardText(card);

            return label;
        }


        //обновление интерфейса игры
        void UpdateInterface()
        {
            labelExampleCompCards.Text = ComputersCards.Count.ToString();
            labelExampleCountCard.Text = Deck.Count.ToString();
            labelExampleMainTrump.Text = CardText(TrumpCard);

            if (GameEnd == true)
            {
                labelExampleStatusOfGame.Text = "закончена";
                labelExampleIsItPlayer.Text = "";
            }
            else
            {
                labelExampleStatusOfGame.Text = "идет";
                labelExampleIsItPlayer.Text = IsItPlayer ? "пользователь" : "компьютер";
            }
            buttonBeaten.Enabled = IsItPlayer && !GameEnd && FlipCard.Count > 0;
            buttonTake.Enabled = !IsItPlayer && !GameEnd;
            flowLayoutPanelTable.Controls.Clear();

            for (int card = 0; card < FlipCard.Count; card++)
            {
                Panel panel = new Panel();
                panel.Size = new Size(160, 120);
                Label label = CreateTableCard(FlipCard[card], 1);
                panel.Controls.Add(label);

                if (ChopCard[card] != null)
                {
                    Label label1 = CreateTableCard(ChopCard[card], 75);
                    panel.Controls.Add(label1);
                }
                flowLayoutPanelTable.Controls.Add(panel);
            }
            flowLayoutPanelUserCards.Controls.Clear();

            foreach (Card card in PLayersCards)
            {
                Card card1 = card;
                Button button = new Button();
                button.Width = 70;
                button.Height = 90;
                button.Margin = new Padding(10);
                button.BackColor = Color.White;
                button.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
                button.ForeColor = CardColor(card);
                button.Text = CardText(card);
                button.Click += delegate { PlayerCardClick(card1); }; //delegate-безопасный ссылочный тип, хранит метод(ы) с определенным параметром. вызываются динамически
                button.Enabled = !GameEnd;
                flowLayoutPanelUserCards.Controls.Add(button);
            }
        }

        //определение победителя
        bool CheckWinner()
        {
            if (Deck.Count > 0)
            {
                return false;
            }
            else
            {
                //return true;
                if (PLayersCards.Count == 0 && ComputersCards.Count == 0)
                {
                    MessageBox.Show("Ничья");
                    GameEnd = true;
                    return true;
                }
                else if (PLayersCards.Count == 0)
                {
                    MessageBox.Show("Пользователь победил");
                    GameEnd = true;
                    return true;
                }
                else if (ComputersCards.Count == 0)
                {
                    MessageBox.Show("Компьютер победил");
                    GameEnd = true;
                    return true;
                }
            }
            return false;
        }

    }
}