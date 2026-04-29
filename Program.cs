class Program
{
    private static int productsNum = 10;
    private static int capacity = 1;
    private static int producersNum = 4;
    private static int consumersNum = 3;
    static void Main(string[] args)
    {
        Console.WriteLine($"Кількість продуктів: {productsNum}\n" +
            $"Розмір сховища: {capacity}\n" +
            $"Кількість виробників: {producersNum}\n" +
            $"Кількість споживачів: {consumersNum}\n. Головний потік розпочав свою роботу.");
        Storage storage = new Storage(capacity);
        int productsPerProducer = productsNum / producersNum;
        int productsPerProducerRemainder = productsNum % producersNum;
        int productsPerConsumer = productsNum / consumersNum;
        int productsPerConsumerRemainder = productsNum % consumersNum;

        Thread[] producerThreads = new Thread[producersNum];
        Thread[] consumerThreads = new Thread[consumersNum];

        int tempProducerIndex = 1;
        for (int i = 1; i < producersNum; i++)
        {
            Producer producer = new Producer($"Виробник {i}-ий", productsPerProducer, tempProducerIndex, storage);
            tempProducerIndex += productsPerProducer;
            producerThreads[i - 1] = new Thread(producer.Produce);
        }
        Producer lastProducer = new Producer($"Виробник {producersNum}-ий", productsPerProducer + productsPerProducerRemainder, tempProducerIndex, storage);
        producerThreads[producersNum - 1] = new Thread(lastProducer.Produce);

        for (int i = 1; i < consumersNum; i++)
        {
            Consumer consumer = new Consumer($"Споживач {i}-ий", productsPerConsumer, storage);
            consumerThreads[i - 1] = new Thread(consumer.Consume);
        }
        Consumer lastConsumer = new Consumer($"Споживач {consumersNum}-ий", productsPerConsumer + productsPerConsumerRemainder, storage);
        consumerThreads[consumersNum - 1] = new Thread(lastConsumer.Consume);

        foreach (Thread thread in producerThreads)
        {
            thread.Start();
        }
        foreach (Thread thread in consumerThreads)
        {
            thread.Start();
        }
        foreach (Thread thread in producerThreads)
        {
            thread.Join();
        }
        foreach (Thread thread in consumerThreads)
        {
            thread.Join();
        }
        Console.WriteLine("Головний потік завершив свою роботу.");
    }
}
    class Consumer
    {
        int productsToConsume;
        string name;
        Storage storage;
        public Consumer(string name, int productsToConsume, Storage storage)
        {
            this.name = name;
            this.productsToConsume = productsToConsume;
            this.storage = storage;
        }
        public void Consume()
        {
            for (int i = 0; i < productsToConsume; i++)
            {
                storage.Get(name);
            }
        }
    }
    class Producer
    {
        int productsToProduce, productIndexToStart;
        string name;
        Storage storage;
        public Producer(string name, int productsToProduce, int productIndexToStart, Storage storage)
        {
            this.name = name;
            this.productsToProduce = productsToProduce;
            this.productIndexToStart = productIndexToStart;
            this.storage = storage;
        }
        public void Produce()
        {
            for (int i = 0; i < productsToProduce; i++)
            {
                storage.Put(name, $"{i + productIndexToStart}-ий продукт");
            }
        }
    }
    class Storage
    {
        int capacity;
        Semaphore FilledSpaces;
        Semaphore EmptySpaces;
        Semaphore Access;
        private readonly List<string> storage = new List<string>();
        public Storage(int capacity)
        {
            this.capacity = capacity;
            this.EmptySpaces = new Semaphore(capacity, capacity);
            this.FilledSpaces = new Semaphore(0, capacity);
            this.Access = new Semaphore(1, 1);
        }
        public void Put(string producerName, string product)
        {
            EmptySpaces.WaitOne();
            Access.WaitOne();
            storage.Add(product);
            Console.WriteLine($"{producerName} поклав у сховище {product}. Всього продуктів: {storage.Count}");
            Access.Release();
            FilledSpaces.Release();
        }
        public void Get(string consumerName)
        {
            FilledSpaces.WaitOne();
            Access.WaitOne();
            string productTemp = storage[0];
            storage.RemoveAt(0);
            Console.WriteLine($"{consumerName} забрав зі сховища {productTemp}. Всього продуктів: {storage.Count}");
            Access.Release();
        EmptySpaces.Release();
    }
    }
