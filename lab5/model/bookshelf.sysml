package BookShelfScenarios {
    part def BookShelf;
    part def Reader;
    use case def AddBook {
        subject library : BookShelf;
        actor reader : Reader;
        objective { doc /* UC-01. Добавить книгу в личный каталог. */ }
    }

    use case def FindBook {
        subject library : BookShelf;
        actor reader : Reader;
        objective { doc /* UC-02. Найти книгу и открыть её карточку. */ }
    }

    use case def SavePage {
        subject library : BookShelf;
        actor reader : Reader;
        objective { doc /* UC-03. Запомнить текущую страницу выбранной книги. */ }
    }

    use case def RestoreLibrary {
        subject library : BookShelf;
        actor reader : Reader;
        objective { doc /* UC-04. Восстановить каталог и позиции чтения из локального снимка. */ }
    }
}
