# Event Schema

This document specifies the events and parameters sent to the analytics system. All analytics event names and parameters must follow this schema and be snake_case.

---

## Events Reference

### 1. Session Events

#### `session_start`
Fired when the app is launched and a new gameplay session starts.

#### `session_end`
Fired when the app is closed, suspended, or sent to background.
* **Parameters**:
  * `duration` (float): Duration in seconds of the active session.

---

### 2. Game Flow Events

#### `level_start`
Fired when a level starts.
* **Parameters**:
  * `level_id` (string/int): The ID of the loaded level.
  * `mechanic_id` (string): The identifier of the mechanic module (e.g. `tile_match`).
  * `attempt_no` (int): The attempt count for this level.

#### `level_complete`
Fired when the player wins/completes the level.
* **Parameters**:
  * `level_id` (string/int): The ID of the completed level.
  * `duration` (float): Duration in seconds from level start to win.
  * `moves` (int): Number of moves made.

#### `level_fail`
Fired when the player loses the level.
* **Parameters**:
  * `level_id` (string/int): The ID of the failed level.
  * `duration` (float): Duration in seconds from level start to lose.
  * `fail_reason` (string): Cause of failure (e.g., `board_full`, `time_out`).

---

### 3. Advertising Events

#### `ad_offer`
Fired when an ad (interstitial or rewarded) becomes eligible to show.
* **Parameters**:
  * `placement` (string): Placement label (e.g., `level_end`, `double_reward`, `add_slot`).
  * `ad_type` (string): Type of ad (`interstitial`, `rewarded`).

#### `ad_shown`
Fired when an ad starting event is successfully logged.
* **Parameters**:
  * `placement` (string): Location of the ad trigger.
  * `ad_type` (string): Type of ad (`interstitial`, `rewarded`).

#### `ad_reward`
Fired when the user watches a rewarded video fully and gets rewarded.
* **Parameters**:
  * `placement` (string): Location where rewarded value was claimed.

---

### 4. In-App Purchase (IAP) Events

#### `iap_initiated`
Fired when a purchase process is initiated by the user.
* **Parameters**:
  * `sku` (string): The product ID of the item being purchased (e.g., `remove_ads`, `coin_pack_s`).

#### `iap_purchase`
Fired when an in-app purchase completes successfully.
* **Parameters**:
  * `sku` (string): The product ID of the purchased item.
  * `price_usd` (float): Price of the package in US Dollars.

---

### 5. Application Feedback Events

#### `rate_us_shown`
Fired when the native "Rate Us" in-app review dialog is shown.

#### `rate_us_accepted`
Fired when the user interacts positively with the rate popup (initiating native flow).
