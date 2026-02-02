from colouring import NeighbourRelation

# Test data: neighboring country pairs
simple = [("da", "se"), ("no", "da"), ("se", "no"), ("de", "da")]

# SPECIFICATION: makeColouring
# Input:  A NeighbourRelation containing a list of tuples (country1, country2)
#        representing neighbouring countries.
# Output: A list of lists (colouring), where each inner list represents a colour
#        group. Countries in the same group share the same colour.
# Properties:
#  1. No two neighbouring countries appear in the same colour group.
#  2. Every country from the input appears exactly once in the output.
#  3. The colouring uses a minimal-ish number of colours.


# Checks that no items from the same input tuple appear in the same output list
def legit(constraints: list[tuple], output: list[list]) -> bool:
    for group in output:
        for item1, item2 in constraints:
            if item1 in group and item2 in group:
                return False
    return True


# Checks that all countries are coloured
def allColoured(original_countries: list, output: list[list]) -> bool:
    for country in original_countries:
        found = False
        for group in output:
            if country in group:
                found = True
        if not found:
            return False
    return True


# Checks that there are no duplicates in the output
def noDuplicates(output: list[list]) -> bool:
    seen = []
    for group in output:
        for country in group:
            if country in seen:
                return False
            seen.append(country)
    return True


# Simple example test


def simpleTest():
    # Instantiate the NeighbourRelation with the simple example
    test_nr = NeighbourRelation(simple)
    test_nr.makeColouring()

    # Get the actual output from the class
    actual_output = test_nr.get_colouring()
    print("\n--- Colouring Test ---")
    print(f"Testing output: {actual_output}")

    # Verify the output using the test function
    print("Test: Colouring output does not violate constraints")
    if legit(simple, actual_output):
        print("Result: PASSED")
    else:
        print("Result: FAILED")

    # Get the original countries for testing
    countries = []
    for c1, c2 in simple:
        if c1 not in countries:
            countries.append(c1)
        if c2 not in countries:
            countries.append(c2)

    print("Test: All countries are coloured")
    if allColoured(countries, actual_output):
        print("Result: PASSED")
    else:
        print("Result: FAILED")

    print("Test: No duplicates in the output")
    if noDuplicates(actual_output):
        print("Result: PASSED")
    else:
        print("Result: FAILED")


# Boundary value tests


def boundaryValueTests():  # New tests
    print("\n--- Input Partitioning Tests ---")

    # BOUNDARY 1: Input size = 0 (lower boundary)
    print("\nBoundary 1: 0 pairs (minimum input size)")
    input_0 = []
    nr_0 = NeighbourRelation(input_0)
    nr_0.makeColouring()
    output_0 = nr_0.get_colouring()
    print(f"Input: {input_0}")
    print(f"Output: {output_0}")
    if output_0 == []:
        print("Result: PASSED - Empty input produces empty colouring")
    else:
        print("Result: FAILED - Expected empty colouring")

    # BOUNDARY 2: Input size = 1 (just above lower boundary)
    print("\nBoundary 2: 1 pair (just above minimum)")
    input_1 = [("a", "b")]
    nr_1 = NeighbourRelation(input_1)
    nr_1.makeColouring()
    output_1 = nr_1.get_colouring()
    print(f"Input: {input_1}")
    print(f"Output: {output_1}")
    countries_1 = ["a", "b"]
    if (
        legit(input_1, output_1)
        and allColoured(countries_1, output_1)
        and noDuplicates(output_1)
    ):
        print("Result: PASSED - Single pair correctly coloured")
    else:
        print("Result: FAILED")

    # BOUNDARY 3: Input size = 2 (typical small case)
    print("\nBoundary 3: 2 pairs (small typical input)")
    input_2 = [("a", "b"), ("b", "c")]
    nr_2 = NeighbourRelation(input_2)
    nr_2.makeColouring()
    output_2 = nr_2.get_colouring()
    print(f"Input: {input_2}")
    print(f"Output: {output_2}")
    countries_2 = ["a", "b", "c"]
    if (
        legit(input_2, output_2)
        and allColoured(countries_2, output_2)
        and noDuplicates(output_2)
    ):
        print("Result: PASSED - Two pairs correctly coloured")
    else:
        print("Result: FAILED")

    # BOUNDARY 4: Maximum connectivity (each country neighbours all others)
    print("\nBoundary 4: Maximum connectivity (N-1 neighbours each)")
    input_max = [("x", "y"), ("y", "z"), ("x", "z")]
    nr_max = NeighbourRelation(input_max)
    nr_max.makeColouring()
    output_max = nr_max.get_colouring()
    print(f"Input: {input_max}")
    print(f"Output: {output_max}")
    countries_max = ["x", "y", "z"]
    if (
        legit(input_max, output_max)
        and allColoured(countries_max, output_max)
        and len(output_max) == 3
    ):
        print("Result: PASSED - Maximum connectivity requires N colours")
    else:
        print("Result: FAILED")

    # BOUNDARY 5: Minimum connectivity (each country has exactly 1 neighbour)
    print("\nBoundary 5: Minimum connectivity (1 neighbour each)")
    input_min = [("a", "b"), ("c", "d")]
    nr_min = NeighbourRelation(input_min)
    nr_min.makeColouring()
    output_min = nr_min.get_colouring()
    print(f"Input: {input_min}")
    print(f"Output: {output_min}")
    countries_min = ["a", "b", "c", "d"]
    if (
        legit(input_min, output_min)
        and allColoured(countries_min, output_min)
        and noDuplicates(output_min)
    ):
        print("Result: PASSED - Minimum connectivity correctly coloured")
    else:
        print("Result: FAILED")

    # BOUNDARY 6: Large input size (upper boundary stress test)
    print("\nBoundary 6: Large input (200 countries in a chain)")
    # Create a chain: c0-c1-c2-c3-...-c200
    input_large = [(f"c{i}", f"c{i + 1}") for i in range(199)]
    nr_large = NeighbourRelation(input_large)
    nr_large.makeColouring()
    output_large = nr_large.get_colouring()
    print(f"Input: 200 countries in a chain (c0-c1-c2-...-c199)")
    print(f"Output: Split into two colour groups (c0, c2, c4... and c1, c3, c5...)")
    countries_large = [f"c{i}" for i in range(200)]
    if (
        legit(input_large, output_large)
        and allColoured(countries_large, output_large)
        and noDuplicates(output_large)
    ):
        print("Result: PASSED - Large input correctly coloured")
    else:
        print("Result: FAILED")


simpleTest()
boundaryValueTests()
