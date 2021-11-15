#pragma once
#include <iostream>
#include <string>
#include <stdio.h>
#include <stdlib.h>
#include <cstring>
#include <string.h>
#define _USE_MATH_DEFINES
#include <math.h>

class StringObjMeshLoader {
public:
	StringObjMeshLoader();
	~StringObjMeshLoader();

	bool load(const std::string& objContents);

	const float* getVerts() const { return m_verts; }
	const float* getNormals() const { return m_normals; }
	const int* getTris() const { return m_tris; }
	int getVertCount() const { return m_vertCount; }
	int getTriCount() const { return m_triCount; }

	std::string _last_error;

private:
	// Explicitly disabled copy constructor and copy assignment operator.
	StringObjMeshLoader(const StringObjMeshLoader&);
	StringObjMeshLoader& operator=(const StringObjMeshLoader&);

	void addVertex(float x, float y, float z, int& cap);
	void addTriangle(int a, int b, int c, int& cap);

	float m_scale;
	float* m_verts;
	int* m_tris;
	float* m_normals;
	int m_vertCount;
	int m_triCount;
};