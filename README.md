Unity Editor version: 6000.2.6f1 (Unity 6.2) for iOS and Windows
Made with Visual Studio Community 2022

## Grid Scripts:

- **Grid:** Attatched to an **empty object**, responsible for drawing grid and has function SnapToGrid which will snap objects to the dimensions of the grid.
    - void Start(): Initiates offsets and grid size and calls DrawGrid().
    - public bool CellIsEmpty(Vector2 rawPosition): Uses virtual mapped array to check whether or not the cell to be placed is empty
    - SnapToGrid(Vector2 rawPosition): *Returns* Vector2(x, y) coords that snap to the grid.
    - DrawGrid(): Draws the grid with the desired offset, cell size, height and width dimensions.
        - MakeLine(Vector3 start, Vector3 end): Used by draw grid to draw lines.
- **GridObject → Grid**: Attatched to same **empty object** as GridManager.
    - void Update(): If there’s a *heldObject* the objects position is automatically snapped to the grid using SnapToGrid(Vector2 rawPosition). If there’s a *heldObject* and a mouse click, the heldObject is placed.
    - private void PlaceTower(): Places the heldObject/ITower
    - public void PickUpObject(GameObject prefabToDrag): Takes in the prefab to place and initializes it as a held object.
    - private Vector2 GetSnappedMousePosition(): Helper for converting a world position to a grid position.
    - private bool IsWithinGrid(Vector2 snappedPos): Ensures that the placement position is within the grid, if not deletes the object.
    

## UI Scripts:

- **SpawnButtonUI → Grid:** Assigns object prefab associated with button.
    - void OnEnable(): ****Activates buttons.
    - void OnDisable(): ****Deactivates buttons.
    - private void OnClick(): Calls gridObjectManager.PickUpObject(prefabToPlace).

## Interfaces:

- **IProjectile**: Interface for all projectile objects in the game.
    - *BaseDamage*: float property (get/set) - Base damage before modifiers
    - *ActiveElements*: List<ElementType> property (get only) - List of elements currently affecting projectile
    - *Velocity*: Vector2 property (get/set) - Current movement velocity
    - *GameObject*: GameObject property (get only) - Reference to the projectile's GameObject
    - ApplyElement(ElementType element): Adds an elemental effect to the projectile
    - DealDamage(IDamageable target): Handles damage calculation and delivery to target
    - UpdateVisuals(): Updates sprite/particle effects based on active elements
- **ITower:** Interface for all tower objects in the game.
    - *IsPlaced*: bool property (get, set) - Detect whether or not the tower has been placed
    - OnPlaced(): What to do when the tower is placed.
- **IShooter → ITower**: Interface for all plants that shoot projectiles.
    - *FireRate*: float property (get only) - Time between shots
    - *DetectionRange*: float property (get only) - Range for detecting zombies
    - ZombieInRange(): *Returns* bool - Checks if zombie exists in detection range
    - Shoot(): Creates and fires a projectile
- **IElementSource**: Interface for objects that apply elemental effects to projectiles.
    - GetElementType(): *Returns* ElementType - The element this source provides
    - CanAffectProjectiles(): *Returns* bool - Whether this source can currently modify projectiles
- **IProjectileConsumer**: Interface for objects that absorb/consume projectiles (like Cannon).
    - ConsumeProjectile(IProjectile proj): Absorbs a projectile and stores its properties
- **IDamageable**: Interface for all entities that can take damage.
    - TakeDamage(float damage): Reduces health by damage amount
    - ApplyStatusEffect(ElementType element, float duration): Applies an elemental status effect

## Abstract Classes:

- **BaseShooter → IShooter**: Abstract base class for all shooter plants. Attached to shooter plant GameObjects.
    - *projectilePrefab*: GameObject - Prefab to instantiate when shooting
    - *firePoint*: Transform - Position where projectiles spawn
    - *projectileSpeed*: float - Speed of fired projectiles
    - *projectileDamage*: float - Base damage of projectiles
    - *fireRate*: float - Time between shots
    - *detectionRange*: float - Range for zombie detection
    - *zombieLayer*: LayerMask - Layer zombies are on
    - *nextFireTime*: float - Time when next shot is allowed
    - protected virtual void Update(): Checks for zombies and shoots at intervals
    - public virtual bool ZombieInRange(): Uses raycast to detect zombies in lane
    - public abstract void Shoot(): Must be implemented by derived classes to define shooting behavior
    - protected virtual IProjectile CreateProjectile(): *Returns* IProjectile - Instantiates and validates projectile prefab
    - protected virtual void OnDrawGizmosSelected(): Draws detection range in editor
- **BaseProjectile → IProjectile**: Abstract base class for all projectile types. Attached to projectile prefab GameObjects.
    - *baseDamage*: float - Base damage before modifiers
    - *speed*: float - Projectile movement speed
    - *activeElements*: List<ElementType> - Elements currently affecting projectile
    - *rb*: Rigidbody2D - Physics component reference
    - *velocity*: Vector2 - Current movement velocity
    - protected virtual void Awake(): Gets Rigidbody2D component
    - protected virtual void Start(): Applies initial velocity
    - protected virtual void OnTriggerEnter2D(Collider2D other): Handles collisions with element sources, consumers, and targets
    - public virtual void ApplyElement(ElementType element): Adds element if not already present, updates visuals
    - public abstract void DealDamage(IDamageable target): Must be implemented to define damage behavior
    - public virtual void UpdateVisuals(): Override to change appearance based on elements
    - protected virtual float GetElementMultiplier(ElementType element, IDamageable target): *Returns* float - Calculates damage multiplier for element interactions

## Enums:

- **ElementType**: Enumeration of all possible elemental states
    - None, Fire, Gas, Sticky, Ice

## Concrete Implementations:

### Towers:

- **PeaShooter → BaseShooter**: Basic shooter plant that fires single peas at regular intervals.
    - public override void Shoot(): Creates projectile with base damage and rightward velocity

### Projectiles:

- **StandardProjectile → BaseProjectile**: Standard projectile with simple damage-and-destroy behavior.
    - public override void DealDamage(IDamageable target): Applies base damage multiplied by element modifiers, applies status effects, destroys self

# Objects:

## Grid System Objects:

### Grid GameObject:

- **Required Components:**
    - **Grid script**
    - **GridObject script**
- **Grid Script Parameters:**
    - *offsetX*: float - Horizontal offset from world origin (default: 0)
    - *offsetY*: float - Vertical offset from world origin (default: 0)
    - *cellSize*: float - Size of each grid cell (default: 1)
    - *width*: int - Number of columns in the grid
    - *height*: int - Number of rows in the grid
    - *lineColor*: Color - Color of grid lines (set in inspector)
- **GridObject Script Parameters:**
    - None (automatically finds Grid component on same GameObject)
- **Setup Notes:**
    - Create empty GameObject named "Grid"
    - Attach both scripts to it
    - Position it where you want the grid's bottom-left corner
    - Set grid dimensions and cell size in inspector

## Tower Objects:

### PeaShooter GameObject:

- **Required Components:**
    - **Sprite Renderer** (visual)
    - **PeaShooter script**
- **Child Objects:**
    - **FirePoint** - Empty GameObject positioned at projectile spawn point
- **PeaShooter Script Parameters:**
    - *projectilePrefab*: GameObject - Drag projectile prefab here
    - *firePoint*: Transform - Drag FirePoint child here
    - *projectileSpeed*: float - Speed projectiles travel (default: 5)
    - *fireRate*: float - Time between shots in seconds (default: 1.5)
    - *projectileDamage*: float - Base damage per shot (default: 10)
    - *detectionRange*: float - How far shooter can detect zombies (default: 10)
    - *zombieLayer*: LayerMask - Set to layer zombies are on
- **Setup Notes:**
    - Position FirePoint child at the "mouth" or front of shooter sprite
    - Make sure zombies are on a separate layer and set zombieLayer accordingly
    - Red gizmo line in editor shows detection range

## Projectiles:

### Standard Projectile:

- **Required Components:**
    - **Sprite Renderer** (visual)
    - **Rigidbody2D**
    - **CircleCollider2D** (or appropriate shape)
    - **StandardProjectile script**
- **Rigidbody2D Settings:**
    - Body Type: **Dynamic**
    - Gravity Scale: **0**
    - Constraints: **Freeze Rotation Z** ✓
- **Collider Settings:**
    - Is Trigger: **✓ Checked**
    - Radius: Adjust to match sprite size
- **StandardProjectile Script Parameters:**
    - *baseDamage*: float - Base damage (usually overridden by shooter)
    - *speed*: float - Movement speed (usually overridden by shooter)
- **Setup Notes:**
    - Create projectile GameObject with sprite and components
    - Save as prefab in Project folder
    - Assign prefab to shooter's projectilePrefab field
    - Ensure projectile layer can interact with zombie layer (Physics2D settings)
