"""
Graph Coloring Algorithm

Implements a greedy graph coloring algorithm to assign colors to nodes
such that no two adjacent nodes share the same color.

Applied to the map coloring problem: assigning colors to countries
such that no neighboring countries have the same color.

Demonstrates:
- Object-oriented programming with encapsulation
- Greedy algorithms
- Graph representation using adjacency lists
- Recursive problem solving
"""


class NeighbourRelation:
    """
    Represents a graph of neighboring relationships and provides graph coloring.

    Attributes:
        __nr: List of tuples representing neighbor pairs
        __nodes: List of all unique nodes in the graph
        __colouring: Result of the coloring algorithm
    """

    def __init__(self, nr):
        self.__nr = nr
        nodes = []
        for c1, c2 in nr:
            if c1 not in nodes:
                nodes.append(c1)
            if c2 not in nodes:
                nodes.append(c2)
        self.__nodes = nodes
        self.__colouring = []

    def __areNeighbours(self, c1, c2):
        return (c1, c2) in self.__nr or (c2, c1) in self.__nr

    def __canExtendColour(self, country, colour):
        for c in colour:
            if self.__areNeighbours(c, country):
                return False
        return True

    def __extendColouring(self, country, colouring):
        if colouring == []:
            return [[country]]
        else:
            colour = colouring[0]
            if self.__canExtendColour(country, colour):
                # Note: Modifies colouring list in place for efficiency
                colouring[0].append(country)
                return colouring
            else:
                return [colour] + self.__extendColouring(country, colouring[1:])

    def makeColouring(self):
        for c in self.__nodes:
            self.__colouring = self.__extendColouring(c, self.__colouring)

    def get_colouring(self):
        return self.__colouring

    def __str__(self):
        return str(self.__colouring)


if __name__ == "__main__":
    simple = [("da", "se"), ("no", "da"), ("se", "no"), ("de", "da")]
    nr = NeighbourRelation(simple)
    nr.makeColouring()
    print(nr)
