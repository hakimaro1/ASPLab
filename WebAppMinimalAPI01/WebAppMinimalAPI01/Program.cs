namespace  WebAppMinimalAPI01
{
    public class Program
    {
      public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();
            builder.Services.AddSingleton<TodoRepository>();

            var app = builder.Build();

            

            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            // GET запрос с параметром id в URL, например: /todos/1
            app.MapGet("/todos/{id}", (int id, TodoRepository repo) =>
            {
                var item = repo.GetById(id);
                // Если нашли — возвращаем объект, если нет — 404 ошибку
                return item is not null ? Results.Ok(item) : Results.NotFound();
            });


            // Регистрируем наш класс как "одиночку" (Singleton),
            // чтобы список жил всё время, пока работает приложение

            // Теперь методы должны учитывать репозиторий - принимать в качестве параметра
            //объект, который буде т создаваться автоматически в контейнере зависимостей:
            // В метод теперь "попадает" экземпляр репозитория автоматически

            app.MapGet("/todos", (TodoRepository repo) => repo.GetAll());


            // Принимаем объект, ID в нем может быть 0 или отсутствовать
            app.MapPost("/todos", (Todo item, TodoRepository repo) => {
                var createdItem = repo.Add(item);
                return Results.Created($"/todos/{createdItem.Id}", createdItem);
            });

            

            // PUT запрос: /todos/1
            app.MapPut("/todos/{id}", (int id, Todo inputItem, TodoRepository repo) =>
            {
                var success = repo.Update(id, inputItem);

                // Если обновили — возвращаем 204 (No Content), если ID не найден — 404
                return success ? Results.NoContent() : Results.NotFound();
            });

            // DELETE запрос: /todos/1
            app.MapDelete("/todos/{id}", (int id, TodoRepository repo) =>
            {
                var deleted = repo.Delete(id);

                // Если удалили — возвращаем 204 (No Content), если нет — 404
                return deleted ? Results.NoContent() : Results.NotFound();
            });



            app.Run();

        }

        // Класс-хранилище (Репозиторий)
        public class TodoRepository
        {
            private readonly List<Todo> _todos = new();
            private int _nextId = 1; // Счетчик для ID

            public TodoRepository()
            {
                // Начальные данные в памяти (seed)
                Add(new Todo { Title = "Изучить Minimal API" });
                Add(new Todo { Title = "Написать первый код" });
            }
            public List<Todo> GetAll() => _todos;
            public Todo Add(Todo item)
            {
                item.Id = _nextId++; // Присваиваем текущий ID и увеличиваем счетчик
                _todos.Add(item);
                return item;
            }
            public Todo? GetById(int id)
            {
                // Ищем первый элемент с подходящим ID или возвращаем null
                return _todos.FirstOrDefault(t => t.Id == id);
            }

           

            public bool Update(int id, Todo updatedItem)
            {
                var existingItem = GetById(id);
                if (existingItem is null) return false;
                // Обновляем поля существующего объекта
                existingItem.Title = updatedItem.Title;
                existingItem.IsCompleted = updatedItem.IsCompleted;

                return true;
            }

            public bool Delete(int id)
            {
                var item = GetById(id);
                if (item is null) return false;

                _todos.Remove(item);
                return true;
            }


        }

        // Класс модели
        public class Todo
        {
            public int Id { get; set; }
            public string Title { get; set; } = string.Empty;
            public bool IsCompleted { get; set; } = false;
        }

        


    }
}

