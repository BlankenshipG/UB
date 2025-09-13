# Performance Testing Guide

## Overview
This guide explains how to use the new performance testing commands to validate your threading optimizations and measure before/after performance improvements.

## New Commands Added

### 1. `/perftest` - Main Performance Testing Command
**Usage:** `/perftest [type] [count]`

**Types:**
- **`/perftest landblock [count]`** - Test landblock save performance
- **`/perftest database [count]`** - Test database parallel performance  
- **`/perftest compare [testname]`** - Compare test results
- **`/perftest results`** - Show all test results
- **`/perftest clear`** - Clear all test results

**Examples:**
```
/perftest                    # Show help
/perftest landblock 1000    # Test with 1000 objects
/perftest database 500      # Test with 500 biotas
/perftest compare latest    # Compare most recent tests
```

### 2. `/loadtestlandblocks` - Simulate Player Load
**Usage:** `/loadtestlandblocks [count]`

**Purpose:** Loads the problematic landblocks from your performance data to simulate the evening player load.

**Examples:**
```
/loadtestlandblocks         # Load 5 test landblocks
/loadtestlandblocks 10      # Load 10 test landblocks
```

### 3. `/testlandblocksaves` - Test 5-Minute Save Cycle
**Usage:** `/testlandblocksaves`

**Purpose:** Simulates the 5-minute landblock save cycle that's causing your performance issues.

## Testing Workflow

### Phase 1: Baseline Performance (Before Changes)
1. **Start performance monitoring:**
   ```
   /serverperformance start cumulative
   ```

2. **Run baseline tests:**
   ```
   /perftest landblock 1000
   /perftest database 1000
   /testlandblocksaves
   ```

3. **Load test landblocks:**
   ```
   /loadtestlandblocks 5
   ```

4. **Monitor during 5-minute intervals:**
   - Check `/serverperformance` every 5 minutes
   - Look for performance spikes
   - Note database queue sizes

### Phase 2: Apply Your Threading Changes
1. **Deploy your `misc_server_optimizations` branch**
2. **Restart the server**
3. **Verify changes are active**

### Phase 3: Test Performance After Changes
1. **Run the same tests:**
   ```
   /perftest landblock 1000
   /perftest database 1000
   /testlandblocksaves
   ```

2. **Load test landblocks again:**
   ```
   /loadtestlandblocks 5
   ```

3. **Monitor during 5-minute intervals:**
   - Compare performance with baseline
   - Check for reduced lag spikes
   - Monitor database queue improvements

## What Each Test Measures

### Landblock Performance Test
- **Single-threaded vs Multi-threaded** processing
- **Object count** impact on performance
- **Processing time** improvements
- **Database queue** changes

### Database Performance Test  
- **Parallel vs Sequential** database operations
- **Biota save** performance
- **Thread utilization** during operations
- **Queue management** efficiency

### Landblock Save Test
- **5-minute save cycle** simulation
- **Main thread blocking** measurement
- **Database queue** impact
- **UpdateGameWorld** performance

## Expected Results

### Before Threading Changes:
- **Single-threaded:** 2000-5000ms for 1000 objects
- **Multi-threaded:** Similar to single-threaded (no improvement)
- **Landblock saves:** 2+ second spikes every 5 minutes
- **Database queue:** Spikes to 300+ items

### After Threading Changes:
- **Single-threaded:** 2000-5000ms for 1000 objects  
- **Multi-threaded:** 500-1500ms for 1000 objects (2-4x improvement)
- **Landblock saves:** Reduced to 200-500ms
- **Database queue:** Stays under 50 items

## Performance Metrics to Monitor

### Key Indicators:
1. **Processing time** (should decrease significantly)
2. **Database queue size** (should stay low)
3. **UpdateGameWorld times** (should be consistent)
4. **5-minute lag spikes** (should be eliminated)

### Commands to Monitor:
```
/serverperformance          # Overall performance
/databasequeueinfo         # Database queue status
/landblockperformance      # Landblock-specific metrics
/perftest results          # Test result history
```

## Troubleshooting

### If Tests Fail:
1. **Check server logs** for error messages
2. **Verify performance monitor** is running
3. **Check database connection** status
4. **Ensure sufficient memory** for test operations

### If No Improvement:
1. **Verify threading changes** are active
2. **Check thread configuration** in server status
3. **Monitor CPU usage** during tests
4. **Review test results** for anomalies

## Advanced Testing

### Custom Test Scenarios:
1. **High-load testing:** Use larger object counts (5000-10000)
2. **Stress testing:** Run multiple tests simultaneously
3. **Endurance testing:** Monitor performance over several hours
4. **Peak-hour simulation:** Load many landblocks and monitor

### Performance Profiling:
1. **CPU profiling:** Monitor thread utilization
2. **Memory profiling:** Check for memory leaks
3. **Database profiling:** Monitor query performance
4. **Network profiling:** Check for bottlenecks

## Success Criteria

### Your Threading Changes Should Achieve:
1. **2-4x improvement** in multi-threaded vs single-threaded performance
2. **Elimination of 2+ second** lag spikes every 5 minutes
3. **Consistent performance** throughout the day
4. **Database queue** staying under 50 items
5. **Smooth gameplay** during peak hours

## Next Steps

1. **Run baseline tests** before deploying changes
2. **Deploy your threading branch** 
3. **Run comparison tests** after deployment
4. **Monitor real-world performance** during peak hours
5. **Validate improvements** with actual player experience

## Support

If you encounter issues with the performance testing:
1. **Check server logs** for detailed error messages
2. **Verify command syntax** and parameters
3. **Ensure sufficient permissions** (Developer access level)
4. **Check server resources** (CPU, memory, database connections)

---

**Remember:** These tests simulate the load that causes your performance issues. The results will show you exactly how much your threading optimizations are improving performance! 🎯 