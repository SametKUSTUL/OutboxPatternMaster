# Outbox Pattern Master

PostgreSQL ve Kafka kullanarak Outbox Pattern implementasyonu.

## Proje Yapısı

- **OutboxPatternMaster.Domain**: Entity'ler (Order, OutboxMessage)
- **OutboxPatternMaster.Infrastructure**: DbContext, Kafka Producer
- **OutboxPatternMaster.API**: REST API (Sipariş oluşturma)
- **OutboxPatternMaster.BackgroundService**: Outbox mesajlarını işleyen worker

## Yaklaşım 1: Background Service ile Polling

1. API'ye sipariş gelir
2. Transaction içinde Order + OutboxMessage kaydedilir
3. Background service her 5 saniyede outbox tablosunu kontrol eder
4. İşlenmemiş mesajları Kafka'ya gönderir
5. Mesaj durumunu günceller

## Kurulum

### 1. Docker ile PostgreSQL ve Kafka'yı başlatın:
```bash
cd docker
docker-compose up -d
```

### 2. Migration oluşturun ve veritabanını güncelleyin:
```bash
cd OutboxPatternMaster.API
dotnet ef migrations add InitialCreate --project ../OutboxPatternMaster.Infrastructure
dotnet ef database update --project ../OutboxPatternMaster.Infrastructure
```

### 3. API'yi çalıştırın:
```bash
cd OutboxPatternMaster.API
dotnet run
```

### 4. Background Service'i çalıştırın:
```bash
cd OutboxPatternMaster.BackgroundService
dotnet run
```

## Test

### Sipariş oluşturma:
```bash
curl -X POST http://localhost:5000/api/orders \
  -H "Content-Type: application/json" \
  -d '{"customerName":"John Doe","totalAmount":150.50}'
```

### Siparişleri listeleme:
```bash
curl http://localhost:5000/api/orders
```

### Kafka mesajlarını dinleme:
```bash
docker exec -it outbox-kafka kafka-console-consumer \
  --bootstrap-server localhost:9092 \
  --topic outbox-events \
  --from-beginning
```

## Sonraki Adım: CDC ile Debezium

İkinci yaklaşım için Debezium ve CDC yapılandırması eklenecek.
