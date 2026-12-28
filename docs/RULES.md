<img src="images/main_image.jpeg" width="auto" alt="Лучник" style="display: block; margin: 20 auto;">

>**Цель игры:** набрать больше всех победных очков к концу партии. Для этого нужно выставлять викингов на карту, добывать ресурсы, захватывать здания, заполнять драккары, забирать трофеи и завершать стройки на личном планшете фьорда.

## Основные механики игры

### 1. Цикл хода и выставление викингов
---

**У каждого игрока свой викинг.**

<p>
  <img src="images/vikings/archer.webp" width="150" alt="Лучник">
  <img src="images/vikings/swordsman.webp" width="150" alt="Мечник">
  <img src="images/vikings/axeman.webp" width="150" alt="Топорщик">
  <img src="images/vikings/spearman.webp" width="150" alt="Копейщик">
</p>

Игроки ходят по очереди, пока у всех не закончатся фигурки викингов (в базовой логике — по 13 на игрока).

* **Обязательное действие — выставить викинга:** игрок ставит фигурку на свободную ячейку ресурса рядом с другим викингом (любого цвета) или драккаром. Занятые другими викингами ячейки ресурсов недоступны.
* **Награда за высадку:** игрок берёт соответствующий тайл ресурса (лес/древесина, пастбище/овцы, горы/золото, поле битвы/топоры) и кладёт на пустую ячейку своего планшета фьорда (после размещения тайлы не двигаются).
* **Ограничение планшета:** если пустых ячеек на планшете фьорда не осталось, новые тайлы брать нельзя.
* **Прочие действия в ход:** по условиям или по желанию игрок может захватывать здания, завершать стройки, выбирать драккар, использовать щит и получать трофей.

### 2. Захват зданий
---

Выставление викинга может сразу принести тайлы зданий (допускается захват нескольких зданий за один ход, если тайлов хватает):

* **Дом:** берётся по 1 тайлу дома за каждый дом, соседствующий с выставленным викингом.

  <img src="images/resources/home_color.webp" width="110" alt="Дом" style="display: block; margin: 20 auto;">

* **Сторожевая башня:** срабатывает при соединении башен своими викингами — берётся по 1 тайлу за каждую башню в связке (повторный захват возможен только при добавлении новой башни).

  <img src="images/resources/tower_color.webp" width="110" alt="Сторожевая башня" style="display: block; margin: 20 auto;">

* **Замок:** привязана к размеру связной группы своих викингов, касающейся замка — 1 тайл за каждые 4 викинга в группе (при росте группы добирают только за «новые» четвёрки, за которые ещё не получали).

  <img src="images/resources/castle_color.webp" width="110" alt="Замок" style="display: block; margin: 20 auto;">

**Здание приняло белый облик - соответвующее здание закончилось в соответвующем тайле.**

<p style="text-align: center; margin: 20px auto;">
  <img src="images/default_builders/home_default.webp" width="110" alt="Белый дом">
  <img src="images/default_builders/tower_default.webp" width="110" alt="Белая сторожевая башня">
  <img src="images/default_builders/castle_default.webp" width="110" alt="Белый замок">
</p>

### 3. Ресурсы, драккары и трофеи
---

* **Ресурсы** — это валюта и условия для заполнения драккаров и завершения строек. Древесина, овцы , золото также дают очки.

  <p style="text-align: center; margin: 20px auto;">
    <img src="images/resources/forest_one.webp" width="100" alt="Древесина">
    <img src="images/resources/knight_one.webp" width="100" alt="Рыцарь">
    <img src="images/resources/sheep_one.webp" width="100" alt="Овца">
    <img src="images/resources/golden_one.webp" width="100" alt="Золото">
  </p>

* **Топоры** используются для получения трофеев с поля трофеев.

  <p style="text-align: center; margin: 20px auto;">
    <img src="images/axes/axes_3score.webp" width="100" alt="Трофей за 3 очка">
    <img src="images/axes/axes_6score.webp" width="100" alt="Трофей за 6 очков">
    <img src="images/axes/axes_10score.webp" width="100" alt="Трофей за 10 очков">
    <img src="images/axes/axes_15score.webp" width="100" alt="Трофей за 15 очков">
    <img src="images/axes/axes_21score.webp" width="100" alt="Трофей за 21 очко">
  </p>

* **Драккары** заполняются ресурсами/бонусами с поля океана и приносят очки за соответствующие типы ресурсов или зданий. Их можно взять 1 раз за ход. Каждый недостроенный драккар — -5 к итоговому счёту (драккар считается достроенным, когда вокруг него есть ресурсы, указанные у него на парусе).

  <p style="text-align: center; margin: 20px auto;">
    <img src="images/drakkars/drakkar_castle.webp" width="100" alt="Драккар замка">
    <img src="images/drakkars/drakkar_forest.webp" width="100" alt="Драккар леса">
    <img src="images/drakkars/drakkar_golden.webp" width="100" alt="Драккар золота">
    <img src="images/drakkars/drakkar_home.webp" width="100" alt="Драккар дома">
    <img src="images/drakkars/drakkar_sheep.webp" width="100" alt="Драккар овец">
    <img src="images/drakkars/drakkar_tower.webp" width="100" alt="Драккар башни">
  </p>

### 4. Стройки и щиты
---

На планшете фьорда у каждого игрока есть стартовые стройки (порт, алтарь, дворец ярла), которые завершаются при выполнении условий и дают очки.

<p style="text-align: center; margin: 20px auto;">
  <img src="images/builders/altar.webp" width="100" alt="Алтарь">
  <img src="images/builders/castle_yarl.webp" width="100" alt="Дворец ярла">
  <img src="images/builders/port.webp" width="100" alt="Порт">
</p>

### Жетоны щитов (один щит можно использовать один раз за игру).

<img src="images/shields/shield_doable_heroes.webp" width="100" alt="Щит дополнительного героя" style="display: block; margin: 20 auto;">

>**Щит +1 герой - дает возможность сходить вторым героем за ход**

<img src="images/shields/shield_double_resource.webp" width="100" alt="Щит удвоения ресурса" style="display: block; margin: 20 auto;">

>**Щит x2 ресурс - если игрок сходит героем после применения этого щита , то в его инвентарь попадет x2 ресурса**

<img src="images/shields/shield_double_resource.webp" width="100" alt="Щит занятия занятой ячейки" style="display: block; margin: 20 auto;">

>**Щит встать на занятый тайл - позволяет сходить на уже занятый тайл.**

### 5. Конец игры и подсчёт очков
---

Когда фигурки викингов исчерпаны, фиксируются итоги по планшету фьорда: ресурсы , захваченные здания, завершённые стройки, драккары и трофеи суммируются. Побеждает игрок с наибольшим счётом.

### Таблица подсчета очков

| Что это | Очки | За что начисляются |
| --- | --- | --- |
| **Ресурсы** |  |  |
| <img src="images/resources/forest_one.webp" width="80" alt="Древесина"> | 1 | За каждую единицу ресурса |
| <img src="images/resources/home_color.webp" width="80" alt="Дом"> | 1 | За каждую единицу ресурса |
| <img src="images/resources/sheep_one.webp" width="80" alt="Овца"> | 1 | За каждую единицу ресурса |
| <img src="images/resources/tower_color.webp" width="80" alt="Сторожевая башня"> | 2 | За каждую единицу ресурса |
| <img src="images/resources/golden_one.webp" width="80" alt="Золото"> | 2 | За каждую единицу ресурса |
| <img src="images/resources/castle_color.webp" width="80" alt="Замок"> | 4 | За каждую единицу ресурса |
| **Завершённые постройки** |  |  |
| <img src="images/builders/port.webp" width="80" alt="Порт"> | 5 | За построенный объект |
| <img src="images/builders/altar.webp" width="80" alt="Алтарь"> | 7 | За построенный объект |
| <img src="images/builders/castle_yarl.webp" width="80" alt="Дворец ярла"> | 9 | За построенный объект |
| **Бонусы драккаров** |  |  |
| <img src="images/drakkars/drakkar_home.webp" width="80" alt="Драккар дома"> | 1 | За каждый ресурс «Дом» |
| <img src="images/drakkars/drakkar_forest.webp" width="80" alt="Драккар леса"> | 1 | За каждый ресурс «Лес» |
| <img src="images/drakkars/drakkar_sheep.webp" width="80" alt="Драккар овец"> | 1 | За каждый ресурс «Овца» |
| <img src="images/drakkars/drakkar_tower.webp" width="80" alt="Драккар башни"> | 2 | За каждый ресурс «Башня» |
| <img src="images/drakkars/drakkar_golden.webp" width="80" alt="Драккар золота"> | 2 | За каждый ресурс «Золото» |
| <img src="images/drakkars/drakkar_castle.webp" width="80" alt="Драккар замка"> | 3 | За каждый ресурс «Замок» |
| **Штраф** |  |  |
| Непостроенный драккар | -5 | За каждый непостроенный драккар |

<br>

>*Примечание: этот проект сделан по мотивам настольной игры «Остров викингов» в учебных целях. Ссылка на официальные правила игры: [ostrov-vikingov-rules.pdf](https://hobbygames.ru/download/rules/ostrov-vikingov-rules.pdf).*