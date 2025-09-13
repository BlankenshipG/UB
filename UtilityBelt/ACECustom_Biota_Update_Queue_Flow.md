# ACECustom Biota Update and Queue Flow

## Overview
This document provides a comprehensive flow diagram of how biotas (game objects) are updated in ACECustom and how the queue system processes data, including parallel/threaded operations and potential client-side vulnerabilities.

## System Architecture Flow

```mermaid
flowchart TD
    %% Client Input Layer
    A[Client Input - players] --> B[Network Layer - sessions]
    B --> C[Inbound Message Queue]
    
    %% Rate Limiting and Validation
    C --> D{Rate limit and valid}
    D -- no --> D1[Throttle or Drop or Disconnect]
    D -- yes --> E[Main Thread Handler]
    
    %% Action Processing
    E --> F[Per-Object Action Queue]
    F --> G[World Manager - World Tick 30-60 FPS]
    
    %% Spatial and Physics Updates
    G --> H{Spatial or physics update}
    H -- yes --> I[Landblock Manager]
    
    %% MISSING: Two separate parallel paths for physics and world objects
    I --> J1[Physics Updates - Parallel ForEach]
    I --> J2[World Object Updates - Parallel ForEach]
    
    J1 --> K1[Physics Worker Threads]
    J2 --> K2[Object Worker Threads]
    
    K1 --> L1[Apply physics updates]
    K2 --> L2[Apply world updates]
    
    L1 --> L[Combine Results]
    L2 --> L
    H -- no --> L
    
    %% Biota Update Queue
    L --> M[Biota Update Queue - pending DB ops]
    M --> N{Queue within limits}
    N -- no --> N1[Backpressure - slow producers and reject non-critical]
    N -- yes --> O{Operation Type}
    
    %% MISSING: Separate read/write database paths
    O -- Write --> O1[Write Task Queue]
    O -- Read --> O2[Read-Only Task Queue]
    
    O1 --> P1[Write Worker Thread]
    O2 --> P2[Read Worker Thread]
    
    P1 --> Q1[SaveBiotasInParallel]
    P2 --> Q2[Read Operations]
    
    Q1 --> R1[Entity Framework Write Context]
    Q2 --> R2[Entity Framework Read Context]
    
    R1 --> S1[SQL Server - Write Operations]
    R2 --> S2[SQL Server - Read Operations]
    
    S1 --> T[Ack and Completion Events]
    S2 --> T
    
    %% MISSING: Performance monitoring thread
    M -.-> PM1[Performance Monitor Thread - 30s intervals]
    O1 -.-> PM1
    O2 -.-> PM1
    
    %% MISSING: Session management threading
    B -.-> SM1[Session Map - ReaderWriterLockSlim]
    
    %% BOTTLENECKS AND CLIENT IMPACT POINTS - FLOW THROUGH SYSTEM
    D -.->|"🚨 BOTTLENECK 1: Rate Limiting"| D2[Client Spam Protection]
    D2 --> D3[Configurable limits per client]
    
    C -.->|"🚨 BOTTLENECK 2: Message Queue Overflow"| C1[Queue Size Monitoring]
    C1 --> C2[Drop excess messages]
    
    F -.->|"🚨 BOTTLENECK 3: Action Queue Buildup"| F1[Per-Object Queue Limits]
    F1 --> F2[Reject new actions if queue full]
    
    M -.->|"🚨 BOTTLENECK 4: Database Queue Overflow"| M1[Queue Size Limits]
    M1 --> M2[Backpressure to clients]
    
    %% CLIENT-SIDE IMPACT SCENARIOS - FLOW THROUGH SYSTEM
    %% Item Info Spam flows through read queue
    A -.->|"💥 CLIENT IMPACT: Item Info Spam"| IMP1[Item Info Requests]
    IMP1 --> C
    IMP1 -.->|"Causes Read Queue Buildup"| O2
    
    %% Movement Spam flows through physics updates
    A -.->|"💥 CLIENT IMPACT: Movement Spam"| IMP2[Movement Updates]
    IMP2 --> C
    IMP2 -.->|"Causes Physics Queue Buildup"| J1
    
    %% Object Creation flows through write queue
    A -.->|"💥 CLIENT IMPACT: Object Creation"| IMP3[Object Creation Requests]
    IMP3 --> C
    IMP3 -.->|"Causes Write Queue Buildup"| O1
    
    %% Character Data flows through read queue
    A -.->|"💥 CLIENT IMPACT: Character Data Requests"| IMP4[Character Data Requests]
    IMP4 --> C
    IMP4 -.->|"Causes Read Queue Buildup"| O2
    
    %% MITIGATION STRATEGIES - APPLIED AT APPROPRIATE POINTS
    D3 --> MIT1[Connection Pooling]
    C2 --> MIT2[Request Validation]
    F2 --> MIT3[Queue Size Monitoring]
    M2 --> MIT4[Database Connection Limits]
    
    %% Apply caching at the appropriate processing points
    IMP1 -.->|"Cache responses"| MIT5[Response Caching]
    IMP2 -.->|"Batch updates"| MIT6[Update Batching]
    IMP3 -.->|"Rate limit creation"| MIT7[Creation Rate Limiting]
    IMP4 -.->|"Cache character data"| MIT8[Data Refresh Limits]
    
    %% PARALLEL/THREADED OPERATIONS
    J1 -.->|"⚡ PARALLEL: Physics Updates"| PAR1[Parallel.ForEach landblock groups]
    J2 -.->|"⚡ PARALLEL: World Updates"| PAR2[Parallel.ForEach landblock groups]
    
    P1 -.->|"⚡ THREADED: Write Operations"| PAR3[Dedicated write worker thread]
    P2 -.->|"⚡ THREADED: Read Operations"| PAR4[Dedicated read worker thread]
    
    PM1 -.->|"⚡ THREADED: Performance Monitoring"| PAR5[Background monitor thread]
    SM1 -.->|"⚡ THREADED: Session Management"| PAR6[ReaderWriterLockSlim]
    
    %% PERFORMANCE MONITORING
    PM1 --> PERF1[Queue Size Tracking]
    PM1 --> PERF2[Operation Timing]
    PM1 --> PERF3[Client Request Rates]
    PM1 --> PERF4[Database Performance]
    
    %% CONFIGURATION OPTIONS
    CONFIG1[MultiThreadedLandblockGroupTicking]
    CONFIG2[MultiThreadedLandblockGroupPhysicsTicking]
    CONFIG3[LandblockManagerParallelOptions]
    CONFIG4[MaximumAllowedSessions]
    CONFIG5[DefaultSessionTimeout]
    
    PAR1 -.-> CONFIG1
    PAR2 -.-> CONFIG1
    PAR3 -.-> CONFIG2
    CONFIG1 -.-> CONFIG3
    CONFIG2 -.-> CONFIG3
    SM1 -.-> CONFIG4
    B -.-> CONFIG5
```

## Key Components and Their Roles

### 1. **WorldManager** - Main Server Loop
- **Thread**: Dedicated "World Manager" thread with `ThreadPriority.AboveNormal`
- **Frequency**: 30-60 FPS world updates
- **Responsibilities**: 
  - Coordinates all major systems
  - Manages world tick timing
  - Handles world open/close states

### 2. **LandblockManager** - Spatial Processing
- **Parallel Operations**: 
  - `TickPhysics()` - Parallel physics updates using `Parallel.ForEach`
  - `TickMultiThreadedWork()` - Parallel world object updates
- **Threading**: Configurable via `ConfigManager.Config.Server.Threading.*`
- **Landblock Groups**: Adjacent landblocks processed on same thread for consistency

### 3. **ActionQueue** - Per-Object Action Processing
- **Implementation**: `ConcurrentQueue<IAction>` for thread safety
- **Processing**: Single-threaded execution in main world tick
- **Performance**: Optional stopwatch measurement for slow actions

### 4. **SerializedShardDatabase** - Database Operations
- **Dual Threads**: 
  - Write worker thread (`_workerThread`)
  - Read-only worker thread (`_workerThreadReadOnly`)
- **Queues**: 
  - `_queue` for write operations
  - `_readOnlyQueue` for read operations
- **Performance Monitoring**: Background thread reporting every 30 seconds

### 5. **NetworkManager** - Client Communication
- **Session Management**: `ReaderWriterLockSlim` for concurrent session access
- **Message Queuing**: `InboundMessageQueue` for client message processing
- **Connection Limits**: Configurable maximum sessions and timeouts

## Queue Types and Priorities

### **High Priority Queues**
1. **InboundMessageQueue** - Client messages (processed first)
2. **ActionQueue** - Game world actions (processed second)
3. **DelayManager** - Delayed actions (processed third)

### **Database Queues**
1. **Write Queue** - Biota saves, updates, deletions
2. **Read Queue** - Character data, inventory, etc.

### **Parallel Processing Queues**
1. **Physics Updates** - Movement, collision detection
2. **World Updates** - AI, timers, effects

## Performance Considerations

### **Threading Configuration**
- **Landblock Processing**: Configurable parallel options
- **Physics Updates**: Separate parallel path from world updates
- **Database Operations**: Dedicated read/write threads
- **Performance Monitoring**: Background thread with configurable intervals

### **Queue Management**
- **Size Limits**: Configurable per-queue limits
- **Backpressure**: Automatic throttling when queues overflow
- **Priority Handling**: Critical operations processed first
- **Performance Tracking**: Real-time monitoring and reporting

## Error Handling and Resilience

### **Queue Overflow Protection**
- **Automatic Throttling**: Slow down producers when queues are full
- **Message Dropping**: Drop non-critical messages to prevent buildup
- **Client Disconnection**: Disconnect clients causing excessive load

### **Database Resilience**
- **Connection Pooling**: Manage database connections efficiently
- **Retry Logic**: Automatic retry for failed operations
- **Performance Degradation**: Graceful degradation under load

## Configuration Options

### **Threading Settings**
```json
{
  "Server": {
    "Threading": {
      "MultiThreadedLandblockGroupTicking": true,
      "MultiThreadedLandblockGroupPhysicsTicking": true,
      "LandblockManagerParallelOptions": {
        "MaxDegreeOfParallelism": 4
      }
    }
  }
}
```

### **Network Settings**
```json
{
  "Server": {
    "Network": {
      "MaximumAllowedSessions": 1000,
      "DefaultSessionTimeout": 300
    }
  }
}
```

## Client-Side Impact Scenarios

### **1. Item Information Requests**
- **Vulnerability**: Clients can spam item info requests
- **Impact**: Database read queue buildup
- **Mitigation**: Rate limiting, response caching

### **2. Movement Updates**
- **Vulnerability**: Rapid position updates
- **Impact**: Physics queue overflow
- **Mitigation**: Movement throttling, update batching

### **3. Object Creation**
- **Vulnerability**: Mass object spawning
- **Impact**: Write queue buildup
- **Mitigation**: Creation rate limiting, queue management

### **4. Character Data Requests**
- **Vulnerability**: Frequent character refreshes
- **Impact**: Read queue saturation
- **Mitigation**: Data caching, refresh limits

## Mitigation Strategies

### **Rate Limiting**
- **Per-Client Limits**: Track and limit requests per client
- **Global Limits**: Server-wide rate limiting
- **Dynamic Adjustment**: Adjust limits based on server load

### **Queue Management**
- **Size Monitoring**: Real-time queue size tracking
- **Automatic Throttling**: Slow down producers when needed
- **Priority Handling**: Process critical operations first

### **Caching and Batching**
- **Response Caching**: Cache frequently requested data
- **Update Batching**: Group multiple updates together
- **Connection Pooling**: Efficient database connection management

### **Performance Monitoring**
- **Real-Time Metrics**: Monitor queue sizes and operation times
- **Alerting**: Notify administrators of performance issues
- **Historical Analysis**: Track performance trends over time

This multi-layered approach ensures the server remains stable and performant even when facing aggressive or malicious client behavior. 