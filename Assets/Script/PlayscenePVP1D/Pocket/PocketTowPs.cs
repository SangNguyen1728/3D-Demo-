using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PocketTowPs : MonoBehaviour
    {
        public enum PoolGameMode
        {
            NineBall,
            EightBall
        }

        public PoolGameMode gameMode = PoolGameMode.EightBall;

        public CueStickController cueStickController;
        public GameManager gameManager;
        public Aiming aiming;

        public TextMeshProUGUI assignBallDisplayText_1, assignBallDisplayText_2, foulText, selectedGroupText, winPlayerText, bottomMessagerText;
        public TextMeshProUGUI targetBallID_1, targetBallID_2;
        public GameObject noGroupImage_01, noGroupImage_02, stripesImage_01, stripesImage_02, solidImage_01, solidImage_02, nineBalls_01, nineBalls_02;

        public Animator bottomMessagerAnimator;

        public Image playerID_01, playerID_02;

        public int currentPlayer = 1;
        public int targetBallNumber = 1;
        public bool gameEnd = false, groupAssigned = false, correctBallPotted = false;

        public bool shotAlreadyResolved = false;

        private bool targetBallScoredThisTurn = false;

        private bool ballPottedThisTurn = false;
        private bool foulCommittedThisTurn = false;
        private bool cueBallPocketedThisTurn = false;
        private bool isNineBallPotted = false;
        private bool hitTargetBallFirst = false;
        private bool anyColoredBallDestroyed = false;
        private bool anyObjectBallScored = false;

        private bool hitCorrectTargetThisShot = false;

        private bool scoredColoredBallThisShot = false;
        private bool scoredOwnGroupBallThisShot = false;

        private int pendingEvents = 0;

        private bool switchingTurn = false;

        public int shotEventVersion = 0;
        public float lastBallEventTime = 0f;

        private List<int> pottedBalls = new List<int>();
        private StringBuilder shotReport = new StringBuilder();

        private List<Collider> player01PottedBalls = new List<Collider>();
        private List<Collider> player02PottedBalls = new List<Collider>();

        public string player01Name, player02Name;
        private string player01Group = "", player02Group = "";
        public TextMeshProUGUI player01NameText, player02NameText, totalTimetext;
        public Slider highlightSlider_01, highlightSlider_02;

        public int totalPottedBallsCount, totalRacksCount;

        public float totalTimeInput, timeRemaining;

        public TextMeshProUGUI currentPottedText01, currentPottedText02, player01NameInWinPanel, player02NameInWinPanel, totalPottedBallText, totalRackText;

        private bool player1Assigned;
        private bool player2Assigned;

        private string player1Group = "";
        private string player2Group = "";

        private int shotCount = 0;
        public bool isFirstShot => shotCount <= 1;

        private List<float> ownBallsPottedThisShot = new List<float>();
        private List<float> opponentBallsPottedThisShot = new List<float>();

        // Extracted helpers
        private TurnManager _turnManager;
        private BallPocketHandler _pocketHandler;
        private GameRules _gameRules;
        private NineBallRules _legacyNineBallRules;

        public event System.Action OnGroupAssigned;
        public event System.Action OnBallOwnershipChanged;

        void Awake()
        {
            _turnManager = new TurnManager(totalTimeInput);
            _turnManager.OnTurnSwitched += newPlayer =>
            {
                currentPlayer = newPlayer;
                timeRemaining = totalTimeInput;
                highlightSlider_01.gameObject.SetActive(currentPlayer == 1);
                highlightSlider_02.gameObject.SetActive(currentPlayer == 2);
            };

            _pocketHandler = new BallPocketHandler(cueStickController, gameManager, aiming);
            _pocketHandler.OnMatchEnded += winner =>
            {
                // Match ended handled by HandleStrokeResult
            };

            _gameRules = gameMode == PoolGameMode.EightBall
                ? (GameRules)new EightBallRules()
                : new NineBallGameRules();

            _legacyNineBallRules = GetComponent<NineBallRules>();
            if (_legacyNineBallRules == null)
                _legacyNineBallRules = gameObject.AddComponent<NineBallRules>();
        }

        void Start()
        {
            if (gameManager == null)
                Debug.LogError("GameManager not assigned!");

            if (cueStickController == null)
                Debug.LogError("CueStickController not assigned!");

            if (aiming == null && gameManager != null)
                aiming = gameManager.GetComponent<Aiming>();

            if (bottomMessagerAnimator != null)
                bottomMessagerText = bottomMessagerAnimator.GetComponentInChildren<TextMeshProUGUI>();

            noGroupImage_01.SetActive(true);
            solidImage_01.SetActive(false);
            stripesImage_01.SetActive(false);
            nineBalls_01.SetActive(false);

            noGroupImage_02.SetActive(true);
            solidImage_02.SetActive(false);
            stripesImage_02.SetActive(false);
            nineBalls_02.SetActive(false);

            ResetUI();

            LoadPlayersInfoData();
            ResetGame();
            LoadRacksAndBallsCount();
            UpdateNextTarget();

            ForceShowUI();
        }

        void Update()
        {
            if (currentPlayer == 1)
            {
                highlightSlider_01.gameObject.SetActive(true);
                highlightSlider_02.gameObject.SetActive(false);
            }
            else if (currentPlayer == 2)
            {
                highlightSlider_01.gameObject.SetActive(false);
                highlightSlider_02.gameObject.SetActive(true);
            }

            _turnManager.UpdateTimer(cueStickController.stopTimer, ref shotAlreadyResolved);
            timeRemaining = _turnManager.TimeRemaining;
        }

        private void ResetUI()
        {
            bottomMessagerAnimator.gameObject.SetActive(true);
            foulText.gameObject.SetActive(false);
            selectedGroupText.gameObject.SetActive(false);
            winPlayerText.gameObject.SetActive(false);
        }

        private void ForceShowUI()
        {
            Debug.Log("FORCE SHOW UI");

            if (player01NameText) player01NameText.gameObject.SetActive(true);
            if (player02NameText) player02NameText.gameObject.SetActive(true);
            if (totalTimetext) totalTimetext.gameObject.SetActive(true);

            if (targetBallID_1) targetBallID_1.gameObject.SetActive(true);
            if (targetBallID_2) targetBallID_2.gameObject.SetActive(true);

            if (assignBallDisplayText_1) assignBallDisplayText_1.gameObject.SetActive(true);
            if (assignBallDisplayText_2) assignBallDisplayText_2.gameObject.SetActive(true);

            if (highlightSlider_01) highlightSlider_01.gameObject.SetActive(true);
            if (highlightSlider_02) highlightSlider_02.gameObject.SetActive(false);

            if (bottomMessagerAnimator)
            {
                bottomMessagerAnimator.gameObject.SetActive(true);
            }

            if (winPlayerText)
                winPlayerText.gameObject.SetActive(false);
        }

        public void NotifyBallOwnershipChanged()
        {
            Debug.Log("[PocketTowPs] OnBallOwnershipChanged -> HUD rebuild");
            OnBallOwnershipChanged?.Invoke();
        }

        public string GetPlayerGroup(int player)
        {
            return player == 1 ? player1Group : player2Group;
        }

        public void ResetGame()
        {
            groupAssigned = false;
            correctBallPotted = false;
            currentPlayer = 1;
            player01Group = "";
            player02Group = "";
            player01PottedBalls.Clear();
            player02PottedBalls.Clear();

            highlightSlider_01.gameObject.SetActive(true);
            highlightSlider_02.gameObject.SetActive(false);
            shotCount = 0;
            _turnManager.RegisterStartShot();

            targetBallID_1.text = "Target Balls";
            targetBallID_2.text = "Target Balls";

            timeRemaining = totalTimeInput;
            cueStickController.stopTimer = false;

            UpdateGroupUI();
        }

        public void LoadPlayersInfoData()
        {
            player01Name = "PLAYER 1";
            player02Name = "PLAYER 2";
            totalTimeInput = 30f;

            player01NameText.text = player01Name;
            player02NameText.text = player02Name;
            totalTimetext.text = totalTimeInput.ToString();

            player01NameInWinPanel.text = player01Name;
            player02NameInWinPanel.text = player02Name;

            _pocketHandler?.SetPlayerNames(player01Name, player02Name);
        }

        private void LoadRacksAndBallsCount()
        {
            totalPottedBallsCount = PlayerPrefs.GetInt("PocketedBallsSaved", 0);
            totalRacksCount = PlayerPrefs.GetInt("RacksCountSaved", 0);

            totalPottedBallText.text = totalPottedBallsCount.ToString();
            totalRackText.text = totalRacksCount.ToString();
        }

        public void SavePocketedBalls()
        {
            totalPottedBallsCount += player01PottedBalls.Count + player02PottedBalls.Count;
            PlayerPrefs.SetInt("PocketedBallsSaved", totalPottedBallsCount);
            LoadRacksAndBallsCount();
        }

        private void UpdateGroupUI()
        {
            bool isNine = gameMode == PoolGameMode.NineBall;

            ApplyGroupIcons(player1Group, isNine, solidImage_01, stripesImage_01, nineBalls_01, noGroupImage_01);
            ApplyGroupIcons(player2Group, isNine, solidImage_02, stripesImage_02, nineBalls_02, noGroupImage_02);

            Debug.Log($"<color=cyan>[PocketTowPs] UpdateGroupUI -> P1={player1Group} | P2={player2Group} | mode={gameMode}</color>");
        }

        private void ApplyGroupIcons(string group, bool isNine,
            GameObject solid, GameObject stripe, GameObject nine, GameObject none)
        {
            if (isNine)
            {
                if (solid) solid.SetActive(false);
                if (stripe) stripe.SetActive(false);
                if (none) none.SetActive(false);
                if (nine) nine.SetActive(true);
                return;
            }

            if (nine) nine.SetActive(false);
            if (solid) solid.SetActive(group == "SOLID");
            if (stripe) stripe.SetActive(group == "STRIPE");
            if (none) none.SetActive(string.IsNullOrEmpty(group));
        }

        public void AssignGroup(string ballTag)
        {
            int nr = GetBallNumber(ballTag);

            if (nr >= 1 && nr <= 7)
            {
                player1Group = currentPlayer == 1 ? "SOLID" : "STRIPE";
                player2Group = currentPlayer == 1 ? "STRIPE" : "SOLID";
            }
            else if (nr >= 9 && nr <= 15)
            {
                player1Group = currentPlayer == 1 ? "STRIPE" : "SOLID";
                player2Group = currentPlayer == 1 ? "SOLID" : "STRIPE";
            }
            else
            {
                return;
            }

            groupAssigned = true;
            player01Group = player1Group;
            player02Group = player2Group;
            UpdateGroupUI();
            OnGroupAssigned?.Invoke();

            Debug.Log("GROUP ASSIGNED");
            Debug.Log("P1 = " + player1Group);
            Debug.Log("P2 = " + player2Group);
        }

        public int GetBallOwner(BallNo ball)
        {
            if (ball == null || ball.isCueBall) return 0;

            int nr = ball.ballNumber;
            if (nr == 8) return 0;

            BallOwnership ow = ball.GetComponent<BallOwnership>();
            if (ow != null && ow.isConverted) return ow.ownerPlayer;

            if (NumberInGroup(nr, player1Group)) return 1;
            if (NumberInGroup(nr, player2Group)) return 2;
            return 0;
        }

        private bool NumberInGroup(int nr, string group)
        {
            if (group == "SOLID") return nr >= 1 && nr <= 7;
            if (group == "STRIPE") return nr >= 9 && nr <= 15;
            return false;
        }

        public bool IsPlayersBall(BallNo ball)
        {
            BallOwnership owner = ball.GetComponent<BallOwnership>();

            if (owner != null && owner.isConverted)
            {
                return owner.ownerPlayer == currentPlayer;
            }

            int nr = ball.ballNumber;

            string group = currentPlayer == 1 ? player1Group : player2Group;

            if (group == "SOLID")
            {
                return nr >= 1 && nr <= 7;
            }

            if (group == "STRIPE")
            {
                return nr >= 9 && nr <= 15;
            }

            return false;
        }

        private void HandlePottedBall(Collider ball, List<Collider> pocketBalls)
        {
            cueStickController.balls.Remove(ball.attachedRigidbody);
            aiming.ballObjects.Remove(ball.gameObject);
            pocketBalls.Add(ball);
            ball.gameObject.SetActive(false);
        }

        public void OnBallEnteredPocket(Collider ball)
        {
            _pocketHandler.OnBallEnteredPocket(
                ball, currentPlayer, targetBallNumber, groupAssigned,
                player1Group, player2Group,
                b => IsPlayersBall(b),
                (p, isOwn, maxHP, curHP) =>
                {
                    if (!isFirstShot)
                    {
                        if (isOwn)
                            ownBallsPottedThisShot.Add(maxHP);
                        else
                            opponentBallsPottedThisShot.Add(curHP);
                    }
                },
                isFirstShot,
                GetBallNumber);

            // Sync state back from handler
            ballPottedThisTurn = _pocketHandler.BallPottedThisTurn;
            correctBallPotted = _pocketHandler.CorrectBallPotted;
            hitTargetBallFirst = _pocketHandler.HitTargetFirstFromController;
            scoredOwnGroupBallThisShot = _pocketHandler.ScoredOwnGroupBallThisShot;
            anyObjectBallScored = _pocketHandler.AnyObjectBallScored;
        }

        public void RegisterPottedBallForStamina(bool isOwnBall, float maxHP, float currentHP)
        {
            if (isFirstShot) return;

            if (isOwnBall)
                ownBallsPottedThisShot.Add(maxHP);
            else
                opponentBallsPottedThisShot.Add(currentHP);
        }

        public IEnumerator RespawnCueBall(Collider ball)
        {
            return _pocketHandler.RespawnCueBallCoroutine(ball);
        }

        public bool IsValidFirstHit8Ball(int nr)
        {
            if (!groupAssigned) return nr != 8;
            if (_gameRules is EightBallRules eightRules)
                return eightRules.IsValidFirstHit(nr, currentPlayer, player1Group, player2Group, groupAssigned);

            if (nr == 8) return false;

            foreach (BallNo b in BallRegistry.All)
            {
                if (b.ballNumber == nr)
                    return GetBallOwner(b) == currentPlayer;
            }

            return false;
        }

        private bool HasClearedGroup(int player)
        {
            if (gameMode == PoolGameMode.EightBall && !groupAssigned) return false;

            foreach (BallNo b in BallRegistry.All)
            {
                if (!b.gameObject.activeInHierarchy) continue;
                if (GetBallOwner(b) == player)
                    return false;
            }

            return true;
        }

        public bool HasClearedCurrentPlayerGroup()
        {
            return HasClearedGroup(currentPlayer);
        }

        private bool CanPocketEightBall(int player)
        {
            return HasClearedGroup(player);
        }

        public void OnBallDestroyed(GameObject ballObj)
        {
            _pocketHandler.OnBallDestroyed(
                ballObj, currentPlayer, targetBallNumber, groupAssigned,
                player1Group, player2Group,
                b => IsPlayersBall(b),
                (p, isOwn, maxHP, curHP) =>
                {
                    if (!isFirstShot)
                    {
                        if (isOwn)
                            ownBallsPottedThisShot.Add(maxHP);
                        else
                            opponentBallsPottedThisShot.Add(curHP);
                    }
                },
                isFirstShot,
                GetBallNumber);

            // Sync state
            anyObjectBallScored = _pocketHandler.AnyObjectBallScored;
            scoredColoredBallThisShot = true;
            anyColoredBallDestroyed = _pocketHandler.AnyColoredBallDestroyed;
            ballPottedThisTurn = _pocketHandler.BallPottedThisTurn;
            correctBallPotted = _pocketHandler.CorrectBallPotted;
            hitTargetBallFirst = _pocketHandler.HitTargetFirstFromController;
            scoredOwnGroupBallThisShot = _pocketHandler.ScoredOwnGroupBallThisShot;
            isNineBallPotted = _pocketHandler.IsNineBallPotted;
        }

        public void AddPendingEvent()
        {
            _pocketHandler.AddPendingEvent();
        }

        public void CompletePendingEvent()
        {
            _pocketHandler.CompletePendingEvent();
        }

        public bool HasPendingEvents()
        {
            return _pocketHandler.HasPendingEvents();
        }

        public void SetHitResult(bool isCorrectHit)
        {
            hitTargetBallFirst = isCorrectHit;
            hitCorrectTargetThisShot = isCorrectHit;
            Debug.Log("SET HIT RESULT = " + isCorrectHit);
        }

        public void RegisterStartShot()
        {
            shotCount++;
            _turnManager.RegisterStartShot();

            ownBallsPottedThisShot.Clear();
            opponentBallsPottedThisShot.Clear();

            for (int p = 1; p <= 2; p++)
            {
                GlaszekManager m = PlayerManagerRegistry.Get(p);
                if (m != null)
                    m.ResetSkillUsage();
            }

            hitTargetBallFirst = false;
            ballPottedThisTurn = false;
            foulCommittedThisTurn = false;
            cueBallPocketedThisTurn = false;
            isNineBallPotted = false;
            anyColoredBallDestroyed = false;
            anyObjectBallScored = false;
            correctBallPotted = false;
            targetBallScoredThisTurn = false;
            shotAlreadyResolved = false;
            scoredOwnGroupBallThisShot = false;
            switchingTurn = false;

            pendingEvents = 0;
            shotReport.Clear();
            shotReport.AppendLine($"<color=white><b>--- PLAYER {currentPlayer} TURN ---</b></color>");
        }

        public void HandleStrokeResult()
        {
            if (shotAlreadyResolved)
            {
                Debug.Log("SHOT ALREADY RESOLVED");
                return;
            }

            shotAlreadyResolved = true;

            if (gameEnd) return;

            // Stamina reward
            if (!isFirstShot && ownBallsPottedThisShot.Count > 0)
            {
                float totalOwn = 0f;
                foreach (var v in ownBallsPottedThisShot) totalOwn += v;

                float totalOpp = 0f;
                foreach (var v in opponentBallsPottedThisShot) totalOpp += v;

                StaminaManager stamina = StaminaManagerRegistry.Get(currentPlayer);
                if (stamina != null)
                {
                    float reward = (totalOwn + totalOpp) / 5f / stamina.rewardDivisor;
                    stamina.AddStamina(reward);
                }
            }

            Debug.Log("========== HANDLE STROKE RESULT ==========");
            Debug.Log("hitTargetFirstFromController = " + hitTargetBallFirst);
            Debug.Log("ballPottedThisTurn = " + ballPottedThisTurn);
            Debug.Log("cueBallPocketedThisTurn = " + cueBallPocketedThisTurn);
            Debug.Log("anyObjectBallScored = " + anyObjectBallScored);

            // Check win condition via game rules
            bool clearedGroup = HasClearedGroup(currentPlayer);
            bool win = _gameRules.CheckWinCondition(
                targetBallNumber,
                foulCommittedThisTurn || cueBallPocketedThisTurn,
                groupAssigned,
                clearedGroup,
                hitTargetBallFirst,
                cueBallPocketedThisTurn);

            if (win)
            {
                if (gameMode == PoolGameMode.EightBall)
                {
                    StartCoroutine(EndMatchRoutine(currentPlayer));
                }
                else
                {
                    gameEnd = true;
                    winPlayerText.text =
                        (currentPlayer == 1 ? player01Name : player02Name) + " YOU WIN";
                    winPlayerText.gameObject.SetActive(true);
                }
                return;
            }

            // FOUL
            if (cueBallPocketedThisTurn || foulCommittedThisTurn)
            {
                Debug.Log("<color=red>FOUL -> SWITCH TURN</color>");

                if (cueBallPocketedThisTurn)
                    StartCoroutine(HandleCueBallPotted());

                SwitchTurn();
                UpdateNextTarget();
                return;
            }

            // Eight-ball: check if 8-ball was potted (win or loss)
            if (gameMode == PoolGameMode.EightBall && isNineBallPotted)
            {
                bool clearedGroup8 = CanPocketEightBall(currentPlayer);
                bool validWin = clearedGroup8 &&
                                hitTargetBallFirst &&
                                !cueBallPocketedThisTurn;

                gameEnd = true;

                if (validWin)
                {
                    Debug.Log("<color=green>VALID 8 BALL WIN</color>");

                    winPlayerText.text =
                        (currentPlayer == 1 ? player01Name : player02Name) + " WON THE MATCH";
                    winPlayerText.gameObject.SetActive(true);

                    SavePocketedBalls();
                }
                else
                {
                    Debug.Log("<color=red>EARLY 8 BALL = LOSE</color>");

                    int winner = currentPlayer == 1 ? 2 : 1;
                    string winnerName = winner == 1 ? player01Name : player02Name;

                    winPlayerText.text = winnerName + " WON THE MATCH";
                    winPlayerText.gameObject.SetActive(true);

                    foulText.gameObject.SetActive(true);
                    foulText.text = "LOST THE MATCH";

                    SavePocketedBalls();
                }

                cueStickController.stopTimer = true;
                return;
            }

            // KEEP TURN LOGIC
            bool keepTurn = hitTargetBallFirst && scoredOwnGroupBallThisShot && !cueBallPocketedThisTurn;

            Debug.Log("KEEP TURN = " + keepTurn);

            if (keepTurn)
            {
                Debug.Log("<color=green>PLAYER GIỮ LƯỢT</color>");
                timeRemaining = totalTimeInput;
            }
            else
            {
                Debug.Log("<color=orange>ĐỔI LƯỢT</color>");
                SwitchTurn();
            }

            UpdateNextTarget();
        }

        public IEnumerator HandleCueBallPotted()
        {
            return _pocketHandler.HandleCueBallPottedCoroutine(foulText, bottomMessagerAnimator, bottomMessagerText, selectedGroupText.gameObject);
        }

        private IEnumerator HideFoulUI()
        {
            return _pocketHandler.HideFoulUICoroutine(foulText);
        }

        public IEnumerator CannotMoveCueBall()
        {
            return _pocketHandler.CannotMoveCueBallCoroutine(bottomMessagerAnimator, bottomMessagerText);
        }

        private void SwitchTurn()
        {
            int newPlayer = _turnManager.SwitchTurn();
            currentPlayer = newPlayer;
            timeRemaining = totalTimeInput;

            highlightSlider_01.gameObject.SetActive(currentPlayer == 1);
            highlightSlider_02.gameObject.SetActive(currentPlayer == 2);

            shotReport.AppendLine(
                $"<color=orange>=> ĐỔI LƯỢT sang Player {currentPlayer}</color>"
            );

            StartCoroutine(_turnManager.UnlockSwitchTurnRoutine());
        }

        public void UpdateNextTarget()
        {
            if (gameMode == PoolGameMode.EightBall)
            {
                string group = currentPlayer == 1 ? player1Group : player2Group;

                bool cleared = HasClearedGroup(currentPlayer);

                if (cleared)
                {
                    targetBallNumber = 8;
                    Debug.Log("<color=green>TARGET = BALL 8</color>");
                    return;
                }

                foreach (BallNo b in BallRegistry.All)
                {
                    if (b.isCueBall) continue;
                    if (!b.gameObject.activeInHierarchy) continue;
                    if (GetBallOwner(b) != currentPlayer) continue;

                    targetBallNumber = b.ballNumber;
                    Debug.Log("<color=cyan>TARGET (8-ball) = " + targetBallNumber + "</color>");
                    return;
                }

                return;
            }

            // 9 BALL MODE
            int minBall = int.MaxValue;

            foreach (BallNo b in BallRegistry.All)
            {
                if (b.isCueBall) continue;
                if (!b.gameObject.activeInHierarchy) continue;

                if (b.ballNumber < minBall)
                {
                    minBall = b.ballNumber;
                }
            }

            if (minBall != int.MaxValue)
            {
                targetBallNumber = minBall;
            }

            Debug.Log("<color=cyan>9BALL TARGET = " + targetBallNumber + "</color>");

            targetBallID_1.text = "TARGET : " + targetBallNumber;
            targetBallID_2.text = "TARGET : " + targetBallNumber;
        }

        private int GetBallNumber(string tag)
        {
            if (tag == "BallNo.9") return 9;
            if (tag.StartsWith("BallNo.") && int.TryParse(tag.Replace("BallNo.", ""), out int n)) return n;
            return 0;
        }

        public IEnumerator EndMatchRoutine(int winner)
        {
            return _pocketHandler.EndMatchRoutineCoroutine(winner, player01Name, player02Name,
                winPlayerText, gameManager,
                SavePocketedBalls,
                ShowWinPanel, ShowGameOverPanel);
        }

        private void ShowWinPanel()
        {
            if (gameManager != null) gameManager.ShowWinPanel();
        }

        private void ShowGameOverPanel()
        {
            if (gameManager != null) gameManager.ShowGameOverPanel();
        }
    }
