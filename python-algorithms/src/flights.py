"""
Flight Data Analysis Module

Analyzes flight data from CSV files to answer queries about:
- Monthly flight counts to specific destinations
- Origin cities for flights to specific destinations
- Seasonal flight counts

Demonstrates:
- File I/O and CSV parsing
- List comprehensions and filtering
- Date string manipulation
- Functional programming patterns in Python
"""


def read_to_list(path):
    """
    Read a CSV file and return contents as a list of lists.

    Args:
        path: Path to the CSV file

    Returns:
        List of lists, where each inner list represents a row with columns split by comma
    """
    with open(path, "r") as file:
        return [line.strip().split(",") for line in file.readlines()]


def copenhagen_flights_by_month(data, show=True):
    """
    Count flights landing in Copenhagen for each month and optionally print results.

    Args:
        data: List of flight records
        show: Whether to print results (default True)

    Returns:
        List of 12 integers representing flight counts for each month
    """
    month_names = [
        "Jan",
        "Feb",
        "Mar",
        "Apr",
        "May",
        "Jun",
        "Jul",
        "Aug",
        "Sep",
        "Oct",
        "Nov",
        "Dec",
    ]
    month_codes = [
        "01",
        "02",
        "03",
        "04",
        "05",
        "06",
        "07",
        "08",
        "09",
        "10",
        "11",
        "12",
    ]

    if show:
        print("Flights to Copenhagen")
    results = []
    for i in range(12):
        count = 0
        for line in data:
            if line[7] == "Copenhagen" and line[1][5:7] == month_codes[i]:
                count += 1
        if show:
            print(month_names[i] + ": ", count)
        results.append(count)
    return results


def ibiza(data):
    """
    Find all unique origin cities for flights to Ibiza.

    Args:
        data: List of flight records

    Returns:
        List of unique city names (no duplicates)
    """
    result = []
    for line in data:
        if line[7] == "Ibiza":
            city = line[4]
            if city not in result:
                result.append(city)
    return result


def spring_2022(data):
    """
    Count total flights during Spring 2022 (March 20th to June 21st inclusive).

    Args:
        data: List of flight records

    Returns:
        Integer count of flights in the date range
    """
    count = 0
    for line in data:
        if line[1][5:7] in ["03"] and line[1][8:10] >= "20":
            count += 1
        if line[1][5:7] in ["04"]:
            count += 1
        if line[1][5:7] in ["05"]:
            count += 1
        if line[1][5:7] in ["06"] and line[1][8:10] <= "21":
            count += 1

    return count


if __name__ == "__main__":
    import os

    # Load flight data from CSV in the same directory as this script
    script_dir = os.path.dirname(os.path.abspath(__file__))
    csv_path = os.path.join(script_dir, "flight_list.csv")
    flights_data = read_to_list(csv_path)

    copenhagen_flights_by_month(flights_data, show=True)

    print("Flights to Ibiza")
    print(ibiza(flights_data))

    print("Total flights in spring 2022:")
    print(spring_2022(flights_data))
