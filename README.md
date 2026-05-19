# USB Signal Generator – Application C#

## Sommaire

- [But de l’application](#but-de-lapplication)
- [Fonctionnement demandé dans le TP](#fonctionnement-demandé-dans-le-tp)
- [Choix des paramètres du signal](#choix-des-paramètres-du-signal)
- [Construction des trames UART](#construction-des-trames-uart)
- [Envoi des données USB / Série](#envoi-des-données-usb--série)
- [Réception des messages](#réception-des-messages)
- [Mode sauvegarde](#mode-sauvegarde)
- [Envoi continu](#envoi-continu)
- [Résumé du fonctionnement global](#résumé-du-fonctionnement-global)

---

# But de l’application

Cette application C# permet de piloter le générateur de signal du PIC32 via une liaison USB CDC vue comme un port série virtuel.

L’utilisateur peut :

- choisir la forme du signal
- régler la fréquence
- régler l’amplitude
- régler l’offset
- envoyer les paramètres au microcontrôleur
- demander une sauvegarde EEPROM
- visualiser les messages transmis et reçus

---

# Fonctionnement demandé dans le TP

Le TP demande une application C# contenant :

- une sélection de la forme du signal
- des réglages numériques
- un bouton de sauvegarde
- une communication série USB
- des zones d’affichage RX/TX
- un choix du port COM

Le programme réalisé respecte cette architecture.

---

# Choix des paramètres du signal

L’utilisateur règle les paramètres avec l’interface graphique.

## Forme du signal

```csharp
private char[] formes = { 'C', 'D', 'S', 'T' };
```

Correspondance :

| Lettre | Signal |
|---|---|
| C | Carré |
| D | Dent de scie |
| S | Sinus |
| T | Triangle |

Le choix est effectué via une ComboBox comme demandé dans le TP.

---

## Fréquence, amplitude et offset

Les valeurs sont récupérées depuis les composants graphiques :

```csharp
signal.Frequence = Convert.ToUInt16(Frequency.Value);
signal.Amplitude = Convert.ToUInt16(Amplitude.Value);
signal.Offset = Convert.ToInt16(Offset.Value);
```

Le TP demande l’utilisation de :

- `NumericUpDown`

pour modifier ces paramètres.

## Arrondi des valeurs

```csharp
private decimal RoundToStep(decimal value, decimal step)
{
    return Math.Round(value / step) * step;
}
```

Cette fonction permet d’arrondir automatiquement une valeur selon un pas défini.

Exemple :

```csharp
RoundToStep(537, 20)
```

Calcul :

```text
537 / 20 = 26.85
Math.Round(26.85) = 27
27 * 20 = 540
```

Résultat :

```text
540
```

Cela permet de garantir des valeurs propres et régulières avant l’envoi au PIC32.

---

# Construction des trames UART

La méthode :

```csharp
public string CoderTrame()
```

construit la trame envoyée au PIC32.

---

## Format demandé dans le TP

```text
!S=TF=2000A=10000O=+5000W=0#
```

---

## Exemple du projet

```csharp
string trame = string.Format(
"!S={0}F={1}A={2}O={3}W={4}#",
formes[FormeIndex],
Frequence,
Amplitude,
offsetString,
Sauvegarde ? 1 : 0);
```

---

## Signification des champs

| Champ | Description |
|---|---|
| `!` | début de trame |
| `S=` | type de signal |
| `F=` | fréquence |
| `A=` | amplitude |
| `O=` | offset |
| `W=` | demande de sauvegarde |
| `#` | fin de trame |

Cette structure permet au microcontrôleur de décoder facilement les paramètres.

---

# Envoi des données USB / Série

L’envoi est réalisé via le port série virtuel USB CDC.

---

## Ouverture du port

```csharp
serialPort1.Open();
```

Le port COM est sélectionné dans :

```csharp
cboPortNames
```

---

## Envoi d’une trame

```csharp
PortSerie.Write(trame);
```

Le programme :

1. construit la trame
2. ouvre le port
3. envoie les données au PIC32

---

# Réception des messages

Le programme affiche également les messages reçus depuis le microcontrôleur.

---

## Détection de réception

```csharp
private void serialPort1_DataReceived(...)
```

Cette fonction est appelée automatiquement lorsqu’une donnée arrive.

---

## Lecture des données

```csharp
bytesRead = serialPort1.Read(buffer, 0, buffer.Length);
```

Le buffer UART est lu puis converti en chaîne de caractères.

---

## Détection de début et fin

Le programme recherche :

```text
!
```

et :

```text
#
```

pour isoler la trame reçue.

Cette méthode suit le protocole défini dans le TP.

---

# Mode sauvegarde

Le TP demande une sauvegarde des paramètres dans l’EEPROM externe.

L’application envoie :

```text
W=1
```

lorsque l’utilisateur active la sauvegarde.

---

## Gestion du bouton

```csharp
private void Save_Bt_Click(object sender, EventArgs e)
```

Le bouton modifie :

```csharp
btSaveValue = true;
```

Puis cette valeur est intégrée dans la trame UART.

---

## Exemple

```text
!S=SF=1000A=500O=+00W=1#
```

Le microcontrôleur comprend alors qu’il doit sauvegarder les paramètres.

---

# Envoi continu

Le programme possède aussi un mode d’envoi automatique.

---

## Timer

```csharp
private void timer1_Tick(object sender, EventArgs e)
```

Toutes les 25 ms :

- une nouvelle trame est envoyée
- les paramètres sont mis à jour

---

## Utilité

Cela permet :

- des mises à jour temps réel
- des tests rapides
- une communication continue avec le générateur

---

# Résumé du fonctionnement global

## Étape 1

L’utilisateur choisit :

- signal
- fréquence
- amplitude
- offset

---

## Étape 2

L’application construit une trame :

```text
!S=SF=1000A=500O=+00W=0#
```

---

## Étape 3

La trame est envoyée via USB CDC :

```csharp
PortSerie.Write(trame);
```

---

## Étape 4

Le PIC32 :

- reçoit les données
- décode les paramètres
- met à jour le générateur de signal

---

## Étape 5

Le PIC32 peut répondre :

```text
!S=SF=1000A=500O=+00WP=1#
```

pour confirmer la sauvegarde.
