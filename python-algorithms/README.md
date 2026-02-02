# Python Algorithms

Data analysis and graph algorithms implemented in Python.

## Projects

### Flight Data Analysis (`flights.py`)

Analyzes flight data from CSV files to answer queries:
- Monthly flight counts to Copenhagen
- Origin cities for flights to Ibiza
- Total flights during Spring 2022

**Data format expected:**
```
flight_id,date,dep_time,dep_code,origin,arr_time,arr_code,destination
FL123,2022-03-21,10:00,500,Paris,12:00,600,Copenhagen
```

### Graph Coloring (`colouring.py`)

Implements a greedy graph coloring algorithm for the map coloring problem.

Given a set of neighboring country pairs, assigns colors such that no two neighbors share the same color.

**Example:**
```python
simple = [("da", "se"), ("no", "da"), ("se", "no"), ("de", "da")]
nr = NeighbourRelation(simple)
nr.makeColouring()
print(nr)  # [['da', 'de'], ['se'], ['no']]
```

## Running

```bash
cd src

# Flight analysis
python3 flights.py

# Graph coloring
python3 colouring.py
```

## Testing

Both modules have comprehensive test suites:

### flights_test.py
- Data validation (date format consistency)
- Property testing (sum verification, no duplicates)
- Example-based tests with controlled data
- Boundary value partitioning for date ranges

### colouring_test.py
- Constraint verification (no neighbors same color)
- Completeness check (all countries colored)
- No duplicate assignments
- Boundary tests (empty input, single pair, maximum connectivity, large input)

```bash
cd src
python3 flights_test.py
python3 colouring_test.py
```
