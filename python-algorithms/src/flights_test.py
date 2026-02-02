import os
from flights import read_to_list, copenhagen_flights_by_month, ibiza, spring_2022

# Load flight data from CSV in the same directory as this script
script_dir = os.path.dirname(os.path.abspath(__file__))
csv_path = os.path.join(script_dir, "flight_list.csv")
flights_data = read_to_list(csv_path)

# SPECIFICATION: copenhagen_flights_by_month
# Input:  A list of flight records, where each record is a list containing:
#        [flight_id, date(YYYY-MM-DD), dep_time, dep_code, origin, arr_time, arr_code, destination]
# Output: A list of 12 integers, where each integer represents the count of flights
#        landing in Copenhagen for that month (index 0 = January, index 11 = December).

# SPECIFICATION: ibiza
# Input:  A list of flight records (same structure as above).
# Output: A list of unique city names from which flights departed to Ibiza.
# Properties:
#  1. No duplicate cities appear in the output list.
#  2. Every city in the output has at least one flight to Ibiza in the input data.

# SPECIFICATION: spring_2022
# Input:  A list of flight records (same structure as above).
# Output: An integer representing the total number of flights during Spring 2022
#        (March 20th to June 21st, both dates included).
# Properties:
#  1. Only flights with dates in the range [2022-03-20, 2022-06-21] are counted.
#  2. Boundary dates (March 20 and June 21) are included in the count.


# Data validation testing:


def test_date_format_consistency():
    # All dates should be in YYYY-MM-DD format (10 chars with dashes at positions 4 and 7)
    print("\n--- Data Validation Testing ---")
    print("Test: All dates follow YYYY-MM-DD format")

    all_valid = True
    for line in flights_data[1:]:
        date = line[1]
        if len(date) != 10 or date[4] != "-" or date[7] != "-":
            all_valid = False
    if all_valid:
        print("Result: PASSED")
    else:
        print("Result: FAILED")


# Property testing:


def test_copenhagen_total():
    # All monthly Copenhagen flights should sum to total Copenhagen flights
    print("\n--- Property Testing ---")
    counts = copenhagen_flights_by_month(flights_data, show=False)
    total = sum(counts)

    # Count total Copenhagen flights directly
    direct_count = sum(1 for line in flights_data if line[7] == "Copenhagen")
    print("Test: All monthly Copenhagen flights should sum to total Copenhagen flights")
    if total == direct_count:
        print("Result: PASSED")
    else:
        print("Result: FAILED")


def test_ibiza_no_duplicates():
    # Ibiza function should return unique cities only
    cities = ibiza(flights_data)
    print("\nTest: Ibiza function should return unique cities only")
    has_duplicates = False
    for i in range(len(cities)):
        for j in range(i + 1, len(cities)):
            if cities[i] == cities[j]:
                has_duplicates = True
    if not has_duplicates:
        print("Result: PASSED")
    else:
        print("Result: FAILED")


def test_ibiza_all_cities_have_flights():  # New test
    # Property 2: Every city in output has at least one flight to Ibiza
    print("\nTest: Every city in Ibiza results has a flight to Ibiza")
    cities = ibiza(flights_data)
    all_valid = True

    for city in cities:
        has_flight = False
        for line in flights_data:
            if line[4] == city and line[7] == "Ibiza":
                has_flight = True
        if not has_flight:
            all_valid = False

    if all_valid:
        print("Result: PASSED")
    else:
        print("Result: FAILED")


# Example tests


def test_with_example_data():
    # Test with controlled data
    test_data = [
        ["FL123", "2022-03-21", "10:00", "500", "Paris", "12:00", "600", "Copenhagen"],
        ["FL124", "2022-03-22", "11:00", "500", "Berlin", "13:00", "600", "Copenhagen"],
        ["FL125", "2022-04-15", "14:00", "500", "Madrid", "16:00", "600", "Ibiza"],
        ["FL126", "2022-04-16", "15:00", "500", "Paris", "17:00", "600", "Ibiza"],
    ]

    # We know the exact answers for this data
    print("\n--- Tests with Example Data ---")
    counts = copenhagen_flights_by_month(test_data, show=False)

    print("Test: Copenhagen March returns 2")
    if counts[2] == 2:  # index 2 is March
        print("Result: PASSED")
    else:
        print("Result: FAILED")

    print("Test: Copenhagen April returns 0")
    if counts[3] == 0:  # index 3 is April
        print("Result: PASSED")
    else:
        print("Result: FAILED")

    print("\nTest: Ibiza from example data returns 2 cities")
    if len(ibiza(test_data)) == 2:
        print("Result: PASSED")
    else:
        print("Result: FAILED")

    print("Test: 'Madrid' in Ibiza results")
    if "Madrid" in ibiza(test_data):
        print("Result: PASSED")
    else:
        print("Result: FAILED")

    print("Test: 'Paris' in Ibiza results")
    if "Paris" in ibiza(test_data):
        print("Result: PASSED")
    else:
        print("Result: FAILED")


# Boundary input partitioning


def test_spring_2022_boundaries():
    # Boundary input partitioning for spring_2022:
    #  Partition 1: Before spring (before March 20) - boundary: March 19
    #  Partition 2: During spring (March 20 - June 21) - boundaries: March 20, June 21
    #  Partition 3: After spring (after June 21) - boundary: June 22

    print("\n--- Boundary Input Partitioning ---")

    # Partition 1: Before spring (boundary value: March 19)
    before_spring = [
        ["FL1", "2022-03-19", "10:00", "500", "Paris", "12:00", "600", "Berlin"],
        ["FL2", "2022-01-15", "10:00", "500", "Paris", "12:00", "600", "Berlin"],
    ]

    # Partition 2: During spring (boundary values: March 20 and June 21)
    during_spring = [
        ["FL3", "2022-03-20", "10:00", "500", "Paris", "12:00", "600", "Berlin"],
        ["FL4", "2022-04-15", "10:00", "500", "Paris", "12:00", "600", "Berlin"],
        ["FL5", "2022-06-21", "10:00", "500", "Paris", "12:00", "600", "Berlin"],
    ]

    # Partition 3: After spring (boundary value: June 22)
    after_spring = [
        ["FL6", "2022-06-22", "10:00", "500", "Paris", "12:00", "600", "Berlin"],
        ["FL7", "2022-08-15", "10:00", "500", "Paris", "12:00", "600", "Berlin"],
    ]

    print("Test: Partition 1 - Before spring (boundary: March 19) returns 0")
    if spring_2022(before_spring) == 0:
        print("Result: PASSED")
    else:
        print("Result: FAILED")

    print(
        "Test: Partition 2 - During spring (boundaries: March 20 & June 21) returns 3"
    )
    if spring_2022(during_spring) == 3:
        print("Result: PASSED")
    else:
        print("Result: FAILED")

    print("Test: Partition 3 - After spring (boundary: June 22) returns 0")
    if spring_2022(after_spring) == 0:
        print("Result: PASSED")
    else:
        print("Result: FAILED")


# Run tests
test_date_format_consistency()
test_copenhagen_total()
test_ibiza_no_duplicates()
test_ibiza_all_cities_have_flights()
test_with_example_data()
test_spring_2022_boundaries()
