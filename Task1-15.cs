//Task 1:
public Text goldText;
public Text crystalText;
public Text foodText;
public Text woodText;
public Text ironText;

void UpdateGold(int amount) {
 goldText.text = "Amount: " + amount.ToString();
}
void UpdateCrystal(int amount) {
 crystalText.text = "Amount: " + amount.ToString();
}
void UpdateFood(int amount) {
 foodText.text = "Amount: " + amount.ToString();
} 
void UpdateFood(int amount) {
 woodText.text = "Amount: " + amount.ToString();
} 
void UpdateFood(int amount) {
 ironText.text = "Amount: " + amount.ToString();
} 

//Task 2:

//What if the audio logic changes (e.g., adding pitch variations)?
void Jump() {
 AudioSource audio = GetComponent<AudioSource>();
 audio.clip = jumpSound;
 audio.Play();
 rb.velocity = Vector2.up * jumpForce;
}
void Shoot() {
 AudioSource audio = GetComponent<AudioSource>();
 audio.clip = shootSound;
 audio.Play();
 Instantiate(bullet);
}

//Task 3:

//What if we add an invulnerability mechanic later?
void TakePhysicalDamage(int amount) {
 health -= amount;
 if (health < 0) health = 0;
 Debug.Log("Health: " + health);
}
void TakeMagicDamage(int amount) {
 health -= amount;
 if (health < 0) health = 0;
 Debug.Log("Health: " + health);
}

//Task 4:

Exercise 4
//What if the spawn effect changes?
void SpawnGoblin() {
 Vector3 spawnPos = transform.position + new Vector3(0, 1, 0);
 Instantiate(goblinPrefab, spawnPos, Quaternion.identity);
 PlaySpawnParticle(spawnPos);
}
void SpawnOrc() {
 Vector3 spawnPos = transform.position + new Vector3(0, 1, 0);
 Instantiate(orcPrefab, spawnPos, Quaternion.identity);
 PlaySpawnParticle(spawnPos);
}
Exercise 5
//What if the map size increases?
void MoveRight() {
 if (transform.position.x < 100f) {
 transform.Translate(Vector3.right * speed * Time.deltaTime);
 }
}
void MoveLeft() {
 if (transform.position.x > -100f) {
 transform.Translate(Vector3.left * speed * Time.deltaTime);
 }
}

//Task 5:

//You are making a simple platformer where a potion just heals 10 HP. What if?
public class HealthPotion {
 public int healAmount = 10;
 public bool isPoisonous = false;
 public float expirationDate = 9999f;
 public string crafterName = "Unknown";
 public string loreDescription = "A basic potion.";
 public void Consume(Player player) {
 if (!isPoisonous && Time.time < expirationDate) {
 player.Heal(healAmount);
 }
 }
}

//Task 6:

//You are making a simple Pac-Man clone where the player just collects dots for points.
public class CollectibleDot {
 public string itemName = "Dot";
 public string itemRarity = "Common";
 public int requiredLevelToEquip = 1;
 public bool canBeSoldToMerchant = true;
 public int pointValue = 10;
 public void Collect(Player player) {
 if (player.level >= requiredLevelToEquip) {
 player.AddScore(pointValue);
 Debug.Log(itemName + " collected! It is " + itemRarity);
 }
 }
}

//Task 7:

// Code 3 -> You are making a Space Invaders clone where the ship ONLY moves left and
right. What if?
public class Spaceship {
 public float moveSpeed = 5f;
 public float flySpeed = 10f;
 public float swimSpeed = 2f;
 public float teleportDistance = 50f;
 public void MoveHorizontal(float input) {
 transform.Translate(Vector3.right * input * moveSpeed * Time.deltaTime);
 }
 public void FlyVertical(float input) {
 // We might need to fly up and down in the sequel
 transform.Translate(Vector3.up * input * flySpeed * Time.deltaTime);
 }
 public void Swim() {
 // Added just in case we add water levels later
 }
}

//Task 8:

//You are making a hyper-casual mobile game (1 tap to jump). What if?
public class PlayerStats {
 public float jumpForce = 5f;
 public float charisma = 10f;
 public float intelligence = 8f;
 public float luck = 5f;
 public float swimmingSpeed = 2f;
}

//Task 9:

//The game only has ONE gun that shoots normal bullets. What if?
public interface IWeaponSystem {
 void Fire();
 void Reload();
 void Jam();
 void AttachSilencer();
 void ChangeFireMode();
}
public class Pistol : IWeaponSystem {
 // Implements all 5 methods, even though 3 of them are empty
}

//Task 10:

//What if someone reads this boolean check?
public bool IsPlayerDead() {
 if (health <= 0) {
 return true;
 } else {
 return false;
 }
}

//Task 11:

//What if we need to initialize a list of starting levels?
List<int> startingLevels = new List<int>();
void Start() {
 startingLevels.Add(1);
 startingLevels.Add(2);
 startingLevels.Add(3);
}

//Task 12:

//What if we need to check the enemy type?
void CheckEnemy(string enemyType) {
 if (enemyType == "Goblin") {
 Attack();
 } else if (enemyType == "Orc") {
 Attack();
 } else if (enemyType == "Troll") {
 Attack();
 } else {
 RunAway();
 }
}

//Task 13:

//What if we need a simple 5-second cooldown timer?
float timer = 0f;
bool isCooldown = true;
void Update() {
 if (isCooldown) {
 timer += Time.deltaTime;
 if (timer >= 5f) {
 isCooldown = false;
 timer = 0f;
 }
 }
}

//Task 14:

//What if we need to find the highest score between two players?
int GetHighestScore(int score1, int score2) {
 List<int> scores = new List<int>();
 scores.Add(score1);
 scores.Add(score2);
 scores.Sort();
 return scores[1];
}