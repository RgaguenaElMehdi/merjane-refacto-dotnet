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
* **Le dossier `Services` est conservé** : il contient les classes à ne pas modifier.

### Tests
Des tests d'intégration ont d'abord figé le comportement existant, avant le refactoring. Des tests unitaires couvrent ensuite chaque policy, dates limites incluses, et `OrderService`.

### Lancer l'application
`dotnet run --project Refacto.DotNet.Controllers --launch-profile http`, puis ouvrir http://localhost:5122/swagger

### Changements volontaires
* Une commande inexistante renvoie un 404 au lieu d'une erreur 500.
* Il y a un seul enregistrement par commande, au lieu d'un par produit.

### Comportements conservés, à valider avec le métier
* Un produit EXPIRABLE en rupture mais non périmé envoie une notification d'expiration.
* Un produit EXPIRABLE sans date d'expiration fait échouer toute la commande.
* Un produit SEASONAL n'est pas vendu si sa saison commence le jour même à minuit.
* Un produit EXPIRABLE qui a expiré plus tôt dans la journée est encore vendu.

### Limites restantes
* `Order` et `Product` gardent leurs attributs de mapping de base de données.
* Les notifications partent avant l'enregistrement : si celui-ci échoue, elles sont déjà envoyées.
* Deux commandes simultanées peuvent vendre la même dernière unité : l'éviter demande un contrôle de concurrence en base.
* Les couches sont des dossiers d'un même projet : le compilateur ne vérifie pas leurs dépendances.
