### Consignes .NET: 
* Ignorez les migrations BDD
* Ne pas modifier les classes qui ont un commentaire: `// WARN: Should not be changed during the exercise
`
* Pour lancer les tests: `dotnet test`

## Démarche de refactoring

### Problèmes identifiés
* Le contrôleur mélangeait HTTP, accès aux données et règles métier.
* Les règles SEASONAL et EXPIRABLE étaient réparties entre deux classes.
* `DateTime.Now` était appelé directement, donc les dates limites n'étaient pas testables.
* Les tests existants ne couvraient presque aucune règle métier.

### Améliorations apportées
* Le contrôleur ne gère plus que HTTP.
* Toutes les règles métier sont dans `Domain/Policies`.
* La gestion du stock est regroupée dans `Product`, qui refuse de vendre un produit en rupture.
* L'heure système n'est lue qu'à un seul endroit.

### Architecture
| Couche | Rôle |
|---|---|
| `Presentation` | Endpoint HTTP et réponse |
| `Application` | Traitement d'une commande, interfaces du repository et de l'horloge |
| `Domain` | Entités et règles métier |
| `Infrastructure` | EF Core et horloge système |

### Décisions
* **Une policy par type de produit** : chaque règle se lit et se teste seule.
* **Les policies retournent un résultat**, et `OrderService` envoie la notification : le domaine ne dépend d'aucun service externe.
* **`IClock`** plutôt que `TimeProvider`, qui n'est intégré qu'à partir de .NET 8.
* **Les notifications partent après l'enregistrement** : un client n'est jamais prévenu d'un changement qui n'a pas été enregistré.
* **Le dossier `Services` est conservé** : `INotificationService` et `NotificationService` portent la consigne `WARN: Should not be changed`. Les déplacer dans `Application` et `Infrastructure` aurait obligé à modifier leur namespace.
* **Des dossiers plutôt que des projets séparés** : pour un seul endpoint, un `.csproj` par couche ajouterait de la complexité sans vrai bénéfice.

### Tests
Des tests d'intégration ont d'abord figé le comportement existant, avant le refactoring. Des tests unitaires couvrent ensuite chaque policy, dates limites incluses, et `OrderService`.

### Changements volontaires
* Une commande inexistante renvoie un 404 au lieu d'une erreur 500.
* Il y a un seul enregistrement par commande, au lieu d'un par produit, et toutes les notifications sont envoyées ensuite.

### Comportements conservés, à valider avec le métier
* Un produit EXPIRABLE en rupture mais non périmé envoie une notification d'expiration.
* Un produit EXPIRABLE sans date d'expiration provoque une erreur 500.
* Un produit SEASONAL n'est pas vendu si sa saison commence le jour même à minuit.
* Un produit EXPIRABLE qui a expiré plus tôt dans la journée est encore vendu.

### Limites restantes
* `Order` et `Product` gardent leurs attributs de mapping de base de données.
* Si l'envoi d'une notification échoue, le stock est déjà enregistré et le client n'est pas prévenu. Solution possible : le pattern Outbox, qui enregistre la notification avec le stock et réessaie l'envoi.
* Deux commandes simultanées peuvent vendre la même dernière unité. Solution possible : la concurrence optimiste d'EF Core sur `Available`, avec un nouvel essai en cas de conflit.
* Les couches étant des dossiers d'un même projet, le compilateur ne vérifie pas leurs dépendances. C'est un choix de simplicité : si l'application grossit, un projet par couche rendrait ces règles obligatoires.
