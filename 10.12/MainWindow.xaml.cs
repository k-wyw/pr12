using System;
using System.Windows;
using System.Windows.Media.Imaging; 

namespace _10._12
{
    public partial class MainWindow : Window
    {
        private Player _player;
        private Enemy _currentEnemy;
        private BattleManager _battleManager = new BattleManager();
        private Random _rnd = new Random();

        public MainWindow()
        {
            InitializeComponent();
            StartNewGame();
        }

        private void StartNewGame()
        {
            _player = new Player();
            _player.CurrentWeapon = new Weapon { Name = "Ржавый меч", Damage = 10, CritChance = 5 };
            _player.CurrentArmor = new Armor { Name = "Кожаная куртка", Defense = 3, DodgeChance = 0 };
            _player.Floor = 1;

            UpdateUI();
            TxtLog.Text = "Игра началась!\n";
            SpawnNextEnemy();
        }

        private void SpawnNextEnemy()
        {
            _player.Floor++;
            int type = _rnd.Next(1, 4);
            string imageName = "goblin.png";

            switch (type)
            {
                case 1:
                    _currentEnemy = new Goblin();
                    imageName = "goblin.png";
                    break;
                case 2:
                    _currentEnemy = new Skeleton();
                    imageName = "skeleton.png";
                    break;
                default:
                    _currentEnemy = new Mage();
                    imageName = "mage.png"; 
                    break;
            }

            try
            {
                string imagePath = "pack://application:,,,/Images/" + imageName;
                ImgEnemy.Source = new BitmapImage(new Uri(imagePath));
            }
            catch
            {
               
            }

            TxtEnemyName.Text = _currentEnemy.Name;
            UpdateEnemyUI();
            TxtLog.AppendText("На вас напал " + _currentEnemy.Name + "!\n");
            UpdateUI();
        }

        private void BtnAttack_Click(object sender, RoutedEventArgs e)
        {
            if (_currentEnemy == null || _currentEnemy.IsDead) return;

            string msg = _battleManager.PlayerAttack(_player, _currentEnemy);
            TxtLog.AppendText(msg + "\n");
            UpdateEnemyUI();

            if (_currentEnemy.IsDead)
            {
                TxtLog.AppendText(_currentEnemy.Name + " побежден!\n");
                SpawnNextEnemy();
                return;
            }

            string enemyMsg = _battleManager.EnemyAttack(_player, _currentEnemy);
            TxtLog.AppendText(enemyMsg + "\n");
            UpdateUI();

            if (_player.HP <= 0)
            {
                TxtLog.AppendText("ВЫ ПОГИБЛИ! Игра окончена.\n");
                MessageBox.Show("Вы проиграли!", "Game Over");
                StartNewGame();
            }
        }

        private void BtnDefend_Click(object sender, RoutedEventArgs e)
        {
            if (_currentEnemy == null || _currentEnemy.IsDead) return;

            string msg = _battleManager.PlayerDefend(_player, _currentEnemy);
            TxtLog.AppendText(msg + "\n");
            UpdateUI();

            if (_player.HP <= 0)
            {
                TxtLog.AppendText("ВЫ ПОГИБЛИ! Игра окончена.\n");
                MessageBox.Show("Вы проиграли!", "Game Over");
                StartNewGame();
            }
        }

        private void UpdateUI()
        {
            TxtPlayerHP.Text = _player.HP + "/" + _player.MaxHP;
            PbPlayerHP.Value = _player.HP;
            TxtWeapon.Text = "Оружие: " + (_player.CurrentWeapon != null ? _player.CurrentWeapon.Name : "Нет");
            TxtArmor.Text = "Броня: " + (_player.CurrentArmor != null ? _player.CurrentArmor.Name : "Нет");
            TxtFloor.Text = "Этаж: " + _player.Floor;
        }

        private void UpdateEnemyUI()
        {
            if (_currentEnemy != null)
                TxtEnemyHP.Text = "HP: " + _currentEnemy.CurrentHP + "/" + _currentEnemy.MaxHP;
        }
    }
}