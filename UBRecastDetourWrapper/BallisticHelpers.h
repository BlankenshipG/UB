#pragma once
#include <math.h>

/*
[UB] WalkSide: 2.495308
[UB] WalkBack: 3.195212
[UB] WalkFront: 3.803824
[UB] RunFront: 12.17224
*/
const float GRAVITY = -9.8000002f;

static float GetBaseSpeed(float runSkill, float burdenMod) {
	float speed = 1.0f;

	if (runSkill >= 800.0f)     // max run speed?
		speed = 18.0f / 4.0f;
	else
		speed = (burdenMod * ((runSkill / (runSkill + 200.0f) * 11.0f) + 4.0f) / 1.0f) / 4.0f;

	return speed;
}

static float GetJumpPowerFromTargetVelocity(float* velocity, float jumpSkill) {
	float burden = 0.5f; // none
	float burdenMod = 1;

	if (burden >= 1.0f && burden < 2.0f)
		burdenMod = 2.0f - burden;
	else if (burden >= 2.0f)
		burdenMod = 0;

	float power = powf(velocity[1], 2.0f) / 19.6f / (burdenMod * (jumpSkill / (jumpSkill + 1300.0f) * 22.2f + 0.05f));
	return power;
}

static float GetJumpHeight(float jumpSkill, float power)
{
	if (power > 1.0f)
		power = 1.0f;
	if (power < 0.0f)
		power = 0.0f;

	float burdenMod = 1.0f;

	float result = burdenMod * (jumpSkill / (jumpSkill + 1300.0f) * 22.2f + 0.05f) * power;

	if (result < 0.35f)
		result = 0.35f;

	return result;
}

static float GetJumpHeightFromTargetVelocity(float* velocity, float jumpSkill) {
	float power = GetJumpPowerFromTargetVelocity(velocity, jumpSkill);
	return GetJumpHeight(jumpSkill, power);
}

static void GetJumpArcPoints(float* startPos, float* endPos, float* wantedVelocity, float time, int arcPointCount, float* arcPoints) {
	for (int s = 0; s < arcPointCount - 1; s++) {
		float quantum = time / (float)arcPointCount * (float)s;
		arcPoints[(s * 3) + 0] = startPos[0] + wantedVelocity[0] * quantum;
		arcPoints[(s * 3) + 1] = startPos[1] + (GRAVITY * 0.5f * quantum * quantum + wantedVelocity[1] * quantum);
		arcPoints[(s * 3) + 2] = startPos[2] + wantedVelocity[2] * quantum;
	}
	arcPoints[((arcPointCount - 1) * 3) + 0] = endPos[0];
	arcPoints[((arcPointCount - 1) * 3) + 1] = endPos[1] + 0.01f;
	arcPoints[((arcPointCount - 1) * 3) + 2] = endPos[2];
}

// adapted from ACE // https://www.forrestthewoods.com/blog/solving_ballistic_trajectories/
static bool SolveBallisticArc(float* projectilePosition, float lateralSpeed, float* targetPosition, float* velocityVector, float& time) {
	// Handling these cases is up to your project's coding standards
	//Debug.Assert(projectilePosition != targetPosition && lateralSpeed > 0, "fts.solve_ballistic_arc called with invalid data");
	velocityVector[0] = 0;
	velocityVector[1] = 0;
	velocityVector[2] = 0;
	time = 0;

	if ((projectilePosition[0] == targetPosition[0] && projectilePosition[1] == targetPosition[1] && projectilePosition[2] == targetPosition[2]) || lateralSpeed <= 0)
		return false;

	float diff[3] = { targetPosition[0] - projectilePosition[0], targetPosition[1] - projectilePosition[1], targetPosition[2] - projectilePosition[2] };
	float diffXY[3] = { diff[0], 0.0f, diff[2] };
	float lateralDist = sqrtf(powf(diff[0], 2.0f) + powf(diff[2], 2.0f));

	if (lateralDist == 0)
		return false;

	time = lateralDist / lateralSpeed;

	velocityVector[0] = diffXY[0] / lateralDist * lateralSpeed;
	velocityVector[2] = diffXY[2] / lateralDist * lateralSpeed;

	// System of equations. Hit max_height at t=.5*time. Hit target at t=time.
	//
	// peak = z0 + vertical_speed*halfTime + .5*gravity*halfTime^2
	// end = z0 + vertical_speed*time + .5*gravity*time^s
	// Wolfram Alpha: solve b = a + .5*v*t + .5*g*(.5*t)^2, c = a + vt + .5*g*t^2 for g, v
	float a = projectilePosition[1]; // initial
	float c = targetPosition[1];     // final

	float b = (4.0f * a + 4.0f * c - GRAVITY * time * time) / 8.0f;

	velocityVector[1] = (2.0f * a - 2.0f * c + GRAVITY * time * time) / (time * 2.0f) * -1.0f;

	return true;
}