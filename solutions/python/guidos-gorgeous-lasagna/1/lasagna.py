"""Functions used in preparing Guido's gorgeous lasagna.

Learn about Guido, the creator of the Python language:
https://en.wikipedia.org/wiki/Guido_van_Rossum

This is a module docstring, used to describe the functionality
of a module and its functions and/or classes.
"""

EXPECTED_BAKE_TIME = 40
PREPERATION_TIME = 2

def bake_time_remaining(elapsed_bake_time):
    """Calculate the bake time remaining.

    Parameters:
        elapsed_bake_time (int): The baking time already elapsed.

    Returns:
        int: The remaining bake time (in minutes) derived from 'EXPECTED_BAKE_TIME'.

    Function that takes the actual minutes the lasagna has been in the oven as
    an argument and returns how many minutes the lasagna still needs to bake
    based on the `EXPECTED_BAKE_TIME`.
    """
    return EXPECTED_BAKE_TIME - elapsed_bake_time
    

def preparation_time_in_minutes(number_of_layers):
    """Calculate the prep time in minutes for a number of layers

    Parameters:
        number_of_layers (int): Number of layers in the lasagna

    Returns:
        int: How many minutes you would spend making them

    Takes the number_of_layers you want to add to the lasagna as an argument and returns how many minutes you would spend making them.
    """
    return PREPERATION_TIME * number_of_layers



def elapsed_time_in_minutes(number_of_layers, elapsed_bake_time):
    """Calculate the time spent in the kitchen

    Parameters:
        number_of_layers (int): Number of layers in the lasagna
        elapsed_bake_time (int): Amount of time Lasagna has spent in the oven

    Returns:
        int: The amount of time spent in the kitchen total

    Function that takes the number of layers the lasagna has, and how much time its been baking already, and returns the total time spent in the kitchen
    """
    return preparation_time_in_minutes(number_of_layers)+elapsed_bake_time
