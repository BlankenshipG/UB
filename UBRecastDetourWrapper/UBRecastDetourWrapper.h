#pragma once
#include <iostream>
#include "UBRecastDetour.h"
#include <msclr\marshal_cppstd.h>

std::string std_string_from_managed(System::String^ str) {
    msclr::interop::marshal_context context;
    return context.marshal_as<std::string>(str);
}