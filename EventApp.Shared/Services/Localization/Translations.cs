namespace EventApp.Shared.Services.Localization;

/// <summary>
/// UI text for every supported language. Order of entries in each Values array must match
/// <see cref="Codes"/>. Missing keys/languages fall back to English at lookup time (see Localizer).
/// </summary>
public static class Translations
{
    public static readonly string[] Codes = { "en", "el", "ru", "fr", "es", "de", "pt" };

    /// <summary>Code -> native display name, for the language picker in Settings.</summary>
    public static readonly (string Code, string NativeName)[] SupportedLanguages =
    {
        ("en", "English"),
        ("el", "Ελληνικά"),
        ("ru", "Русский"),
        ("fr", "Français"),
        ("es", "Español"),
        ("de", "Deutsch"),
        ("pt", "Português"),
    };

    private static readonly (string Key, string[] Values)[] Entries =
    {
        ("nav.home", new[] { "Home", "Αρχική", "Главная", "Accueil", "Inicio", "Start", "Início" }),
        ("nav.tickets", new[] { "My Tickets", "Τα Εισιτήριά μου", "Мои билеты", "Mes billets", "Mis entradas", "Meine Tickets", "Meus bilhetes" }),
        ("nav.friends", new[] { "Friends", "Φίλοι", "Друзья", "Amis", "Amigos", "Freunde", "Amigos" }),
        ("nav.profile", new[] { "Profile", "Προφίλ", "Профиль", "Profil", "Perfil", "Profil", "Perfil" }),
        ("nav.settings", new[] { "Settings", "Ρυθμίσεις", "Настройки", "Paramètres", "Configuración", "Einstellungen", "Configurações" }),
        ("nav.logout", new[] { "Logout", "Αποσύνδεση", "Выйти", "Déconnexion", "Cerrar sesión", "Abmelden", "Sair" }),
        ("nav.login", new[] { "Login", "Σύνδεση", "Войти", "Connexion", "Iniciar sesión", "Anmelden", "Entrar" }),
        ("nav.logoutConfirmTitle", new[] { "Confirm Logout", "Επιβεβαίωση Αποσύνδεσης", "Подтвердите выход", "Confirmer la déconnexion", "Confirmar cierre de sesión", "Abmeldung bestätigen", "Confirmar saída" }),
        ("nav.logoutConfirmBody", new[] { "Are you sure you want to log out?", "Είστε σίγουροι ότι θέλετε να αποσυνδεθείτε;", "Вы уверены, что хотите выйти?", "Voulez-vous vraiment vous déconnecter ?", "¿Seguro que quieres cerrar sesión?", "Möchten Sie sich wirklich abmelden?", "Tem certeza de que deseja sair?" }),
        ("nav.logoutConfirmYes", new[] { "Yes, Logout", "Ναι, Αποσύνδεση", "Да, выйти", "Oui, se déconnecter", "Sí, cerrar sesión", "Ja, abmelden", "Sim, sair" }),
        ("nav.logoutConfirmNo", new[] { "No, Cancel", "Όχι, Ακύρωση", "Нет, отмена", "Non, annuler", "No, cancelar", "Nein, abbrechen", "Não, cancelar" }),

        ("header.searchPlaceholder", new[] { "Search events...", "Αναζήτηση εκδηλώσεων...", "Поиск событий...", "Rechercher des événements...", "Buscar eventos...", "Veranstaltungen suchen...", "Pesquisar eventos..." }),
        ("header.settings", new[] { "Settings", "Ρυθμίσεις", "Настройки", "Paramètres", "Configuración", "Einstellungen", "Configurações" }),
        ("header.login", new[] { "Log In", "Σύνδεση", "Войти", "Connexion", "Iniciar sesión", "Anmelden", "Entrar" }),

        ("home.filter", new[] { "Filter", "Φίλτρο", "Фильтр", "Filtrer", "Filtrar", "Filtern", "Filtrar" }),
        ("home.map", new[] { "Map", "Χάρτης", "Карта", "Carte", "Mapa", "Karte", "Mapa" }),
        ("home.calendar", new[] { "Calendar", "Ημερολόγιο", "Календарь", "Calendrier", "Calendario", "Kalender", "Calendário" }),
        ("home.friends", new[] { "Friends", "Φίλοι", "Друзья", "Amis", "Amigos", "Freunde", "Amigos" }),
        ("home.yourMap", new[] { "Your Map", "Ο Χάρτης σου", "Ваша карта", "Votre carte", "Tu mapa", "Deine Karte", "Seu mapa" }),
        ("home.favorited", new[] { "Favorited", "Στα Αγαπημένα", "В избранном", "Favori", "Favorito", "Favorisiert", "Favoritado" }),
        ("home.ticketPurchased", new[] { "Ticket purchased", "Αγορασμένο εισιτήριο", "Билет куплен", "Billet acheté", "Entrada comprada", "Ticket gekauft", "Bilhete comprado" }),
        ("home.searchPlaceholder", new[] { "Search by title, location, or category...", "Αναζήτηση με τίτλο, τοποθεσία ή κατηγορία...", "Поиск по названию, месту или категории...", "Rechercher par titre, lieu ou catégorie...", "Buscar por título, ubicación o categoría...", "Suche nach Titel, Ort oder Kategorie...", "Pesquisar por título, local ou categoria..." }),
        ("home.filterByCategory", new[] { "Filter by category", "Φιλτράρισμα ανά κατηγορία", "Фильтр по категории", "Filtrer par catégorie", "Filtrar por categoría", "Nach Kategorie filtern", "Filtrar por categoria" }),
        ("home.clearAll", new[] { "Clear all", "Εκκαθάριση όλων", "Очистить все", "Tout effacer", "Borrar todo", "Alle löschen", "Limpar tudo" }),
        ("home.done", new[] { "Done", "Ολοκλήρωση", "Готово", "Terminé", "Listo", "Fertig", "Concluído" }),
        ("home.noEvents", new[] { "No events found.", "Δεν βρέθηκαν εκδηλώσεις.", "События не найдены.", "Aucun événement trouvé.", "No se encontraron eventos.", "Keine Veranstaltungen gefunden.", "Nenhum evento encontrado." }),
        ("home.viewDetails", new[] { "View Details", "Προβολή Λεπτομερειών", "Подробнее", "Voir les détails", "Ver detalles", "Details anzeigen", "Ver detalhes" }),
        ("home.soldOut", new[] { "Sold Out", "Εξαντλήθηκαν", "Билеты закончились", "Complet", "Agotado", "Ausverkauft", "Esgotado" }),
        ("home.searchShort", new[] { "Search events", "Αναζήτηση εκδηλώσεων", "Поиск событий", "Rechercher des événements", "Buscar eventos", "Veranstaltungen suchen", "Pesquisar eventos" }),
        ("home.nearYou", new[] { "Near you", "Κοντά σου", "Рядом с вами", "Près de vous", "Cerca de ti", "In deiner Nähe", "Perto de você" }),
        ("home.showMore", new[] { "Show more", "Εμφάνιση περισσότερων", "Показать ещё", "Afficher plus", "Mostrar más", "Mehr anzeigen", "Mostrar mais" }),
        ("home.allCategories", new[] { "All", "Όλα", "Все", "Tout", "Todo", "Alle", "Tudo" }),
        ("nav.create", new[] { "Create", "Δημιουργία", "Создать", "Créer", "Crear", "Erstellen", "Criar" }),
        ("home.cancelled", new[] { "Cancelled", "Ακυρώθηκε", "Отменено", "Annulé", "Cancelado", "Abgesagt", "Cancelado" }),
        ("home.postponed", new[] { "Postponed", "Αναβλήθηκε", "Перенесено", "Reporté", "Aplazado", "Verschoben", "Adiado" }),
        ("home.offSale", new[] { "Not on sale", "Εκτός πώλησης", "Не в продаже", "Pas en vente", "No a la venta", "Nicht im Verkauf", "Fora de venda" }),
        ("home.left", new[] { "left", "απομένουν", "осталось", "restantes", "disponibles", "übrig", "restantes" }),
        ("home.loadError", new[] { "Couldn't load events:", "Δεν ήταν δυνατή η φόρτωση εκδηλώσεων:", "Не удалось загрузить события:", "Impossible de charger les événements :", "No se pudieron cargar los eventos:", "Veranstaltungen konnten nicht geladen werden:", "Não foi possível carregar os eventos:" }),
        ("home.retry", new[] { "Retry", "Δοκιμάστε ξανά", "Повторить", "Réessayer", "Reintentar", "Erneut versuchen", "Tentar novamente" }),
        ("home.loadingMessage", new[] { "Finding events near you...", "Αναζήτηση εκδηλώσεων κοντά σου...", "Ищем события рядом с вами...", "Recherche d'événements près de vous...", "Buscando eventos cerca de ti...", "Suche nach Veranstaltungen in deiner Nähe...", "Procurando eventos perto de você..." }),
        ("home.distanceAway", new[] { "away", "απόσταση", "от вас", "de distance", "de distancia", "entfernt", "de distância" }),

        ("settings.appPreferences", new[] { "Application Preferences", "Προτιμήσεις Εφαρμογής", "Настройки приложения", "Préférences de l'application", "Preferencias de la aplicación", "Anwendungseinstellungen", "Preferências do aplicativo" }),
        ("settings.darkMode", new[] { "Enable Dark Mode", "Ενεργοποίηση Σκοτεινής Λειτουργίας", "Включить тёмную тему", "Activer le mode sombre", "Activar modo oscuro", "Dunklen Modus aktivieren", "Ativar modo escuro" }),
        ("settings.notifications", new[] { "Receive Push Notifications", "Λήψη Ειδοποιήσεων Push", "Получать push-уведомления", "Recevoir des notifications push", "Recibir notificaciones push", "Push-Benachrichtigungen erhalten", "Receber notificações push" }),
        ("settings.language", new[] { "Language", "Γλώσσα", "Язык", "Langue", "Idioma", "Sprache", "Idioma" }),
        ("settings.distanceUnit", new[] { "Distance Unit", "Μονάδα Απόστασης", "Единица расстояния", "Unité de distance", "Unidad de distancia", "Entfernungseinheit", "Unidade de distância" }),
        ("settings.unitMiles", new[] { "Miles", "Μίλια", "Мили", "Miles", "Millas", "Meilen", "Milhas" }),
        ("settings.unitKm", new[] { "Kilometers", "Χιλιόμετρα", "Километры", "Kilomètres", "Kilómetros", "Kilometer", "Quilômetros" }),
        ("settings.searchRadius", new[] { "Search Radius", "Ακτίνα Αναζήτησης", "Радиус поиска", "Rayon de recherche", "Radio de búsqueda", "Suchradius", "Raio de busca" }),
        ("settings.save", new[] { "Save Changes", "Αποθήκευση Αλλαγών", "Сохранить изменения", "Enregistrer les modifications", "Guardar cambios", "Änderungen speichern", "Salvar alterações" }),
        ("settings.saving", new[] { "Saving...", "Αποθήκευση...", "Сохранение...", "Enregistrement...", "Guardando...", "Speichern...", "Salvando..." }),
        ("settings.saved", new[] { "Settings saved successfully!", "Οι ρυθμίσεις αποθηκεύτηκαν με επιτυχία!", "Настройки успешно сохранены!", "Paramètres enregistrés avec succès !", "¡Configuración guardada correctamente!", "Einstellungen erfolgreich gespeichert!", "Configurações salvas com sucesso!" }),
        ("settings.saveError", new[] { "Could not save settings.", "Δεν ήταν δυνατή η αποθήκευση ρυθμίσεων.", "Не удалось сохранить настройки.", "Impossible d'enregistrer les paramètres.", "No se pudieron guardar los ajustes.", "Einstellungen konnten nicht gespeichert werden.", "Não foi possível salvar as configurações." }),
        ("settings.loginRequired", new[] { "Please log in to manage your settings.", "Παρακαλώ συνδεθείτε για να διαχειριστείτε τις ρυθμίσεις σας.", "Войдите, чтобы управлять настройками.", "Veuillez vous connecter pour gérer vos paramètres.", "Inicia sesión para gestionar tus ajustes.", "Bitte melde dich an, um deine Einstellungen zu verwalten.", "Faça login para gerenciar suas configurações." }),

        ("profile.title", new[] { "User Profile", "Προφίλ Χρήστη", "Профиль пользователя", "Profil utilisateur", "Perfil de usuario", "Benutzerprofil", "Perfil do usuário" }),
        ("profile.changePhoto", new[] { "Change photo", "Αλλαγή φωτογραφίας", "Изменить фото", "Changer la photo", "Cambiar foto", "Foto ändern", "Alterar foto" }),
        ("profile.displayName", new[] { "Display name", "Όνομα εμφάνισης", "Отображаемое имя", "Nom d'affichage", "Nombre visible", "Anzeigename", "Nome de exibição" }),
        ("profile.save", new[] { "Save", "Αποθήκευση", "Сохранить", "Enregistrer", "Guardar", "Speichern", "Salvar" }),
        ("profile.saving", new[] { "Saving...", "Αποθήκευση...", "Сохранение...", "Enregistrement...", "Guardando...", "Speichern...", "Salvando..." }),
        ("profile.cancel", new[] { "Cancel", "Ακύρωση", "Отмена", "Annuler", "Cancelar", "Abbrechen", "Cancelar" }),
        ("profile.editProfile", new[] { "Edit Profile", "Επεξεργασία Προφίλ", "Редактировать профиль", "Modifier le profil", "Editar perfil", "Profil bearbeiten", "Editar perfil" }),
        ("profile.welcome", new[] { "Welcome to your profile! You can view and edit your personal information here.", "Καλώς ήρθες στο προφίλ σου! Μπορείς να δεις και να επεξεργαστείς τα προσωπικά σου στοιχεία εδώ.", "Добро пожаловать в ваш профиль! Здесь вы можете просматривать и редактировать личную информацию.", "Bienvenue sur votre profil ! Vous pouvez consulter et modifier vos informations personnelles ici.", "¡Bienvenido a tu perfil! Aquí puedes ver y editar tu información personal.", "Willkommen in deinem Profil! Hier kannst du deine persönlichen Daten ansehen und bearbeiten.", "Bem-vindo ao seu perfil! Você pode ver e editar suas informações pessoais aqui." }),
        ("profile.loginRequired", new[] { "Please log in to view your profile.", "Παρακαλώ συνδεθείτε για να δείτε το προφίλ σας.", "Войдите, чтобы просмотреть свой профиль.", "Veuillez vous connecter pour voir votre profil.", "Inicia sesión para ver tu perfil.", "Bitte melde dich an, um dein Profil zu sehen.", "Faça login para ver seu perfil." }),
        ("profile.goToLogin", new[] { "Go to Login", "Μετάβαση στη Σύνδεση", "Перейти к входу", "Aller à la connexion", "Ir a iniciar sesión", "Zum Login", "Ir para login" }),
        ("profile.updateSuccess", new[] { "Profile updated successfully!", "Το προφίλ ενημερώθηκε με επιτυχία!", "Профиль успешно обновлён!", "Profil mis à jour avec succès !", "¡Perfil actualizado correctamente!", "Profil erfolgreich aktualisiert!", "Perfil atualizado com sucesso!" }),
        ("profile.updateError", new[] { "Could not save your profile.", "Δεν ήταν δυνατή η αποθήκευση του προφίλ σας.", "Не удалось сохранить профиль.", "Impossible d'enregistrer votre profil.", "No se pudo guardar tu perfil.", "Profil konnte nicht gespeichert werden.", "Não foi possível salvar seu perfil." }),
    };

    private static readonly Dictionary<string, Dictionary<string, string>> Map = Build();

    private static Dictionary<string, Dictionary<string, string>> Build()
    {
        var map = Codes.ToDictionary(code => code, _ => new Dictionary<string, string>());
        foreach (var (key, values) in Entries)
        {
            for (var i = 0; i < Codes.Length; i++)
            {
                map[Codes[i]][key] = i < values.Length ? values[i] : values[0];
            }
        }
        return map;
    }

    public static string Get(string languageCode, string key)
    {
        if (Map.TryGetValue(languageCode, out var byKey) && byKey.TryGetValue(key, out var value))
        {
            return value;
        }
        return Map["en"].TryGetValue(key, out var fallback) ? fallback : key;
    }
}
