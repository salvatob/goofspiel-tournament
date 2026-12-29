# Goofspiel (GOPS): Base Rules & Thesis Variants

**Goofspiel**—also known in academic literature as **GOPS** (*Game of Pure Strategy*)—is a 2-player, zero-sum, simultaneous-move card game. From a game-theory and mechanism-design perspective, it is modeled as a **sequential discrete all-pay auction**.

---

## 1. Default Rules (Standard Goofspiel)

### 1.1 Components & Setup
* **Players:** 2 players (Player 1 and Player 2).
* **Decks:** Three suits of $N$ cards numbered $1$ through $N$ (standard deck size is $N = 13$, i.e., Ace $= 1$ through King $= 13$).
  * **Player 1 Bidding Hand ($H_1$):** One full suit $\{1, \dots, N\}$.
  * **Player 2 Bidding Hand ($H_2$):** One full suit $\{1, \dots, N\}$.
  * **Prize Deck ($P$):** The third suit $\{1, \dots, N\}$, placed face-down in the center.
* **Initial Scores:** Both players start with $0$ points.

### 1.2 Round Flow (Repeated for $N$ Rounds)
Each round consists of four steps:
1. **Prize Reveal:** Flip the top card $p_t \in P$ from the prize deck face-up. *(In the **deterministic / open-deck** variant used in many AI search benchmarks, the order of prizes is known in advance; in standard play, the prize deck is shuffled.)*
2. **Simultaneous Bid:** Both players secretly choose one card from their remaining hand ($b_1 \in H_1$, $b_2 \in H_2$) and reveal them simultaneously.
3. **Allocation & Tie Resolution:**
   * **If $b_1 > b_2$:** Player 1 wins the prize and gains $p_t$ points.
   * **If $b_2 > b_1$:** Player 2 wins the prize and gains $p_t$ points.
   * **If $b_1 = b_2$ (Tie):** The prize card $p_t$ is discarded and neither player scores points. *(Alternative common casual rule: split the prize $p_t / 2$ between both players.)*
4. **Payment (All-Pay Rule):** **Both** players permanently discard the card they played ($H_1 \leftarrow H_1 \setminus \{b_1\}$, $H_2 \leftarrow H_2 \setminus \{b_2\}$), regardless of who won the round.

### 1.3 Game End & Objective
* After $N$ rounds, all hands and the prize deck are empty.
* Any leftover cards (none in standard All-Pay) are worth $0$.
* The player with the highest total prize score wins.
* In academic solvers, the standard objective is maximizing **expected point differential** ($\max \mathbb{E}[S_1 - S_2]$), because it keeps states independent of the current score.

### 1.4 Key Mathematical Properties of Default Goofspiel
* **Hand-Size Symmetry:** Because both players discard exactly one card every round, $|H_1| = |H_2|$ is always preserved.
* **Additive, Independent Prizes:** Winning prize $p_i$ does not affect the point value of winning prize $p_j$.
* **No Pure-Strategy Equilibrium:** Any deterministic strategy can be counter-exploited by playing one rank higher in almost every round (and playing $1$ against the opponent's highest card). Optimal play strictly requires **mixed strategies**.

---

## 2. Variations Discussed for the Thesis

Below is the complete list of rule modifications, auction mechanisms, scoring changes, and game-level constraints we discussed to break existing solver assumptions and create a modular comparative benchmark.

### 2.1 Payment Mechanisms (Replacing All-Pay)
| Mechanism | Rule | Core Strategic & Algorithmic Impact |
| :--- | :--- | :--- |
| **Winner-Pays (First-Price)** | Only the **winner** discards their bid card; the **loser keeps their card** in hand. | Destroys hand-size symmetry ($\|H_1\| \neq \|H_2\|$), expanding the hand state space from $\sum \binom{N}{k}^2$ to $4^N$. Creates strong card-conservation horizon effects. |
| **Vickrey (Second-Price)** | The higher bidder wins the prize and discards their card **closest in rank to the loser's bid**; the loser keeps their card. | Breaks hand-size symmetry and defeats standard offline DP solvers. Because budgets are finite across future rounds, truthful bidding is *not* dominant-strategy incentive-compatible (non-DSIC), preserving bluffing and mixed strategies. *(Note: discrete cards approximate true Vickrey pricing; if you hold $\{9, 11\}$, bid $11$, and beat $3$, you are forced to pay $9$.)* |

### 2.2 Bidding Space & Action Options
* **Yield (`0`) Action:**
  * On any round, a player may choose to bid `0` instead of spending a card from their hand.
  * If one player bids $c > 0$ and the opponent yields (`0`), under Vickrey pricing the winner pays `0` (keeps their card $c$) and claims the prize for free.
  * Prevents forced overpays on low-value prizes when holding only high cards, while creating a "price-driving vs. free-steal" tension in the stage matrix.
* **Integer Coin Pool (Discussed & Rejected):**
  * Replacing discrete cards $\{1, \dots, N\}$ with a single scalar integer budget $B$ (e.g., $B = 100$ coins).
  * *Why we rejected it:* Enables exact Vickrey payments, but collapses denomination identity (loss of "change-making" traps), shrinks the global state space enough to allow trivial offline DP solving, and ruins bitboard move-generation speed.
* **Continuous / Real-Valued Budgets (Discussed & Rejected):**
  * Creates an infinite branching factor and breaks Zobrist transposition tables.

### 2.3 Tie-Resolution Mechanisms (When $b_1 = b_2$)
Standard GOPS discards tied prizes. We discussed three rollover-based alternatives that stack the unclaimed prize into a `CurrentPot` carried into the next round:

1. **Return-Bids + Rollover *(Zero Attrition)*:**
   * Both players **take their tied cards back** into their hands; the prize rolls over into `CurrentPot`.
   * Completely immune to card-burn bullying. Ties act as a "re-deal with a bigger pot" while leaking information about how both players valued the prize.
   * No extra state beyond `CurrentPot`.
2. **Burn-on-Tie + Rollover *(Symmetric Attrition)*:**
   * Both players **discard** their tied cards immediately; the prize rolls over into `CurrentPot`.
   * Keeps state compact (only `CurrentPot` needed). Trailing players with more cards can tactically mirror high cards to inflate the pot and wipe out the leader's defenses, though quasi-linear scoring keeps mirroring point-neutral.
3. **Escrow Rollover *(Pure Vickrey)*:**
   * Non-zero tied cards are placed into an `EscrowMask` on the table. When a later round breaks the tie, the pot winner **permanently burns** their escrowed cards while the loser **reclaims** theirs back into their hand.
   * On the final round ($R = N$), any unresolved tie simply discards the unclaimed pot and escrowed cards (since constant offsets cancel out in a zero-sum game).
   * Creates high-variance, non-linear valuation swings—making **Pot-Volatility Quiescence Extensions** and neural leaf evaluators particularly valuable.

### 2.4 Scoring & Prize Valuations
* **Quasi-Linear Terminal Scoring ($2\times$ Prize Weights + Leftover Card Value):**
  * Every prize card is worth double its face value ($2p_t$), and unspent cards remaining in a player's hand at the end of the game add their face value directly to that player's final score:
    $$\text{Score} = \sum_{\text{won}} 2p_t + \sum_{c \in H_{\text{final}}} c$$
  * Eliminates trivial final-round card dumping and creates **"poison prize" traps**, where winning a low prize with a high card lowers your net score.
* **Non-Additive / Combinatorial & Streak Bonuses:**
  * Prizes carry binary suits/sets (e.g., collecting 3 matching prizes gives a $+K$ synergy bonus) or round-adjacency bonuses (winning 2 consecutive rounds grants a streak bonus).
  * Turns individual round values dependent on future/past wins, creating severe horizon traps for shallow depth-limited search.
* **Asymmetric Private Values:**
  * Prizes are worth different amounts to each player, shifting the game toward general-sum / non-constant-sum dynamics.

### 2.5 Objective Functions
* **Expected Value (EV) Difference ($\max \mathbb{E}[S_1 - S_2]$):**
  * Standard academic objective. Keeps states score-independent, maximizing Zobrist transposition-table hit rates.
* **Match Win Probability ($\max \mathbb{P}(S_1 > S_2)$):**
  * Players only care about scoring $> 50\%$ of total points to win the match.
  * Forces `ScoreDiff` into the state key, enables early mathematical clinching cutoffs, and induces sharp endgame discontinuities (risk-averse play when ahead, high-variance bluffing when behind).

### 2.6 Deck Ordering & Information Modes
* **Shuffled / Random Prize Deck:** Standard GOPS; adds explicit chance nodes between rounds.
* **Deterministic / Fixed Open Deck:** The full prize sequence is known in advance (removes chance nodes; widely used in SMAB/Double Oracle papers).
* **Imperfect-Information Variant (Discussed as Literature Context):** Hidden bid outcomes or hidden opponent cards (requires belief states / CFR over information sets).

### 2.7 Time Constraints & Match Structure
* **Shared Match Chess Clock:**
  * Each player receives a total time budget for the entire match that pauses the moment they lock in their hidden bid.
  * Because the joint branching factor shrinks from $(N+1)^2$ in Round 1 down to $1$ in Round $N$—and escrow pots create uneven criticality—this enables dynamic time-allocation heuristics (including supervised ML allocators) and offline **Opening Books**.

### 2.8 Scope Constraints (Ruled Out)
* **Multiplayer ($3+$ Players) GOPS:** Explicitly excluded to keep the thesis strictly **2-player zero-sum** (avoiding PPAD-complete Nash computation, non-interchangeable equilibria, temporary coalitions, and "kingmaker" dynamics).
