using System;
using UnityEngine;
using Unity.Jobs;
using Unity.Collections;
using UnityEngine.Jobs;
using Unity.Burst;

public class Flock : MonoBehaviour
{
	[SerializeField] Transform playerTransform;

	[Header("Spawn Setup")]
	[SerializeField] private ObjetPoisson espece; // Scriptable object de l'espèce de poisson
	[SerializeField] private GameObject prefabPlaceholder;
	[SerializeField] private FlockUnit[] avaliableflockUnitPrefabs;
	[SerializeField] private int flockSize;
	[SerializeField] private Vector3 spawnBounds;

	[Header("Speed Setup")]
	[Range(0, 10)]
	[SerializeField] private float _minSpeed;
	public float minSpeed { get { return _minSpeed; } }
	[Range(0, 10)]
	[SerializeField] private float _maxSpeed;
	public float maxSpeed { get { return _maxSpeed; } }


	[Header("Detection Distances")]

	[Range(0, 10)]
	[SerializeField] private float _cohesionDistance;
	public float cohesionDistance { get { return _cohesionDistance; } }

	[Range(0, 10)]
	[SerializeField] private float _avoidanceDistance;
	public float avoidanceDistance { get { return _avoidanceDistance; } }

	[Range(0, 10)]
	[SerializeField] private float _aligementDistance;
	public float aligementDistance { get { return _aligementDistance; } }

	[Range(0, 10)]
	[SerializeField] private float _obstacleDistance;
	public float obstacleDistance { get { return _obstacleDistance; } }

	[SerializeField] private Vector3 _limitesNage = new Vector3(10f, 4f, 10f);
	public Vector3 limitesNage { get { return _limitesNage; } }


	[Header("Behaviour Weights")]

	[Range(0, 10)]
	[SerializeField] private float _cohesionWeight;
	public float cohesionWeight { get { return _cohesionWeight; } }

	[Range(0, 10)]
	[SerializeField] private float _avoidanceWeight;
	public float avoidanceWeight { get { return _avoidanceWeight; } }

	[Range(0, 10)]
	[SerializeField] private float _aligementWeight;
	public float aligementWeight { get { return _aligementWeight; } }

	[Range(0, 100)]
	[SerializeField] private float _boundsWeight;
	public float boundsWeight { get { return _boundsWeight; } }

	[Range(0, 100)]
	[SerializeField] private float _obstacleWeight;
	public float obstacleWeight { get { return _obstacleWeight; } }

	public FlockUnit[] allUnits { get; set; }
	private FlockUnit flockUnitPrefab;
    private VieJoueur vieJoueur;

    private void Start()
    {
        vieJoueur = playerTransform.GetComponentInParent<VieJoueur>();
        SetRandomValues();
        GenerateUnits();
    }

    private void SetRandomValues()
	{
		_cohesionWeight = UnityEngine.Random.Range(1f, 10f);
		_aligementWeight = UnityEngine.Random.Range(1f, 10f);
		_avoidanceWeight = UnityEngine.Random.Range(1f, 10f);
		_minSpeed = UnityEngine.Random.Range(0f, 1f);
		_maxSpeed = UnityEngine.Random.Range(1f, 3f);

		// Réglages de la fiche du scriptable object
		if (espece != null)
		{
			// Plugger les valeurs
			_minSpeed = espece.vitesse.x;
			_maxSpeed = espece.vitesse.y;
			_avoidanceDistance = espece.distanceVoisinage;
			_obstacleDistance = espece.distanceDetection;
		}
	}

	private float ReactionJoueur()
	{
		if (espece == null) return -1f;
		switch (espece.temperament)
		{
			case Temperament.Agressif: return 1f;
			case Temperament.Neutre: return 0f;
			default: return -1f;
		}
	}

	/// <summary>
	// Appliquer couleur sur le placeholder poisson
	/// </summary>
	private void AppliquerCouleur(GameObject modele, Color couleur)
	{
		MaterialPropertyBlock bloc = new MaterialPropertyBlock();
		foreach (Renderer rendu in modele.GetComponentsInChildren<Renderer>())
		{
			rendu.GetPropertyBlock(bloc);
			bloc.SetColor("_BaseColor", couleur);
			bloc.SetColor("_Color", couleur);
			rendu.SetPropertyBlock(bloc);
		}
	}

	private void OnDrawGizmosSelected()
	{
		Gizmos.color = Color.cyan;
		Gizmos.DrawWireCube(transform.position, limitesNage);
	}

	private void Update()
	{
		NativeArray<Vector3> unitForwardDirections = new NativeArray<Vector3>(allUnits.Length, Allocator.TempJob);
		NativeArray<Vector3> unitPositions = new NativeArray<Vector3>(allUnits.Length, Allocator.TempJob);
		NativeArray<Vector3> currentVelocities = new NativeArray<Vector3>(allUnits.Length, Allocator.TempJob);
		NativeArray<float> allUnitsSpeeds = new NativeArray<float>(allUnits.Length, Allocator.TempJob);
		NativeArray<Vector3> nouvellesDirections = new NativeArray<Vector3>(allUnits.Length, Allocator.TempJob);
		NativeArray<Vector3> nouvellesPositions = new NativeArray<Vector3>(allUnits.Length, Allocator.TempJob);
		NativeArray<float> nouvellesVitesses = new NativeArray<float>(allUnits.Length, Allocator.TempJob);
		for (int i = 0; i < allUnits.Length; i++)
		{
			unitForwardDirections[i] = allUnits[i].myTransform.forward;
			unitPositions[i] = allUnits[i].myTransform.position;
			currentVelocities[i] = allUnits[i].currentVelocity;
			allUnitsSpeeds[i] = allUnits[i].speed;
		}
		MoveJob moveJob = new MoveJob
		{
			unitForwardDirections = unitForwardDirections,
			unitPositions = unitPositions,
			currentVelocities = currentVelocities,
			allUnitsSpeeds = allUnitsSpeeds,
			nouvellesDirections = nouvellesDirections,
			nouvellesPositions = nouvellesPositions,
			nouvellesVitesses = nouvellesVitesses,
			flockPosition = transform.position,
			limitesNage = limitesNage,
			cohesionDistance = cohesionDistance,
			aligementDistance = aligementDistance,
			avoidanceDistance = avoidanceDistance,
			obstacleDistance = obstacleDistance,
			cohesionWeight = cohesionWeight,
			aligementWeight = aligementWeight,
			avoidanceWeight = avoidanceWeight,
			obstacleWeight = obstacleWeight,
			boundsWeight = boundsWeight,
			angle = flockUnitPrefab.FOVAngle,
			minSpeed = minSpeed,
			maxSpeed = maxSpeed,
			smoothDamp = flockUnitPrefab.smoothDamp,
			deltaTime = Time.deltaTime,
			playerPosition = playerTransform.position,
			vitesseRotation = espece != null ? espece.vitesseRotation : 1f,
			reactionJoueur = ReactionJoueur(),
			randomDirection = UnityEngine.Random.insideUnitSphere
		};

		JobHandle jobHandle = moveJob.Schedule(allUnits.Length,100);
		jobHandle.Complete();

		for (int i = 0; i < allUnits.Length; i++)
		{
			allUnits[i].myTransform.forward = nouvellesDirections[i];
			allUnits[i].myTransform.position = nouvellesPositions[i];
			allUnits[i].currentVelocity = currentVelocities[i];
			allUnits[i].speed = nouvellesVitesses[i];
		}
		unitForwardDirections.Dispose();
		unitPositions.Dispose();
		currentVelocities.Dispose();
		allUnitsSpeeds.Dispose();
		nouvellesDirections.Dispose();
		nouvellesPositions.Dispose();
		nouvellesVitesses.Dispose();
	}

	// enlever un poisson du banc
	public void RetirerPoisson(FlockUnit poisson)
	{
		int index = Array.IndexOf(allUnits, poisson);
		if (index < 0) return;
		FlockUnit[] restants = new FlockUnit[allUnits.Length - 1];
		Array.Copy(allUnits, 0, restants, 0, index);
		Array.Copy(allUnits, index + 1, restants, index, allUnits.Length - index - 1);
		allUnits = restants;
		Destroy(poisson.gameObject);
	}

	private void GenerateUnits()
	{
		allUnits = new FlockUnit[flockSize];
		for (int i = 0; i < flockSize; i++)
		{
			var randomVector = UnityEngine.Random.insideUnitSphere;
			randomVector = new Vector3(randomVector.x * spawnBounds.x, randomVector.y * spawnBounds.y, randomVector.z * spawnBounds.z);
			var spawnPosition = transform.position + randomVector;
			var rotation = Quaternion.Euler(0, UnityEngine.Random.Range(0, 360), 0);
			var prefab = avaliableflockUnitPrefabs[UnityEngine.Random.Range(0, avaliableflockUnitPrefabs.Length)];
			if (i == 0)
				flockUnitPrefab = prefab;
			allUnits[i] = Instantiate(prefab, spawnPosition, rotation);
			if (espece != null)
			{
				GameObject modeleAUtiliser = espece.prefabModele != null ? espece.prefabModele : prefabPlaceholder;
				if (modeleAUtiliser != null)
				{
					GameObject modele = Instantiate(modeleAUtiliser, allUnits[i].myTransform);
					if (modeleAUtiliser == prefabPlaceholder)
						AppliquerCouleur(modele, espece.couleurPlaceholder);
				}
				allUnits[i].AssignerFiche(espece);
				allUnits[i].myTransform.localScale = Vector3.one * UnityEngine.Random.Range(espece.echelle.x, espece.echelle.y);
			}
			else
			{
                // Si aucune espèce est assignée, échelle aléatoire entre 0.7 et 1.3
                allUnits[i].myTransform.localScale = Vector3.one * UnityEngine.Random.Range(0.7f, 1.3f);
			}
            allUnits[i].AssignerCible(vieJoueur, playerTransform);
            allUnits[i].AjusterCollider();
			allUnits[i].AssignFlock(this);
			allUnits[i].InitializeSpeed(UnityEngine.Random.Range(minSpeed, maxSpeed));
		}
	}
}


[BurstCompile]
public struct MoveJob : IJobParallelFor
{
	[ReadOnly] public NativeArray<Vector3> unitForwardDirections;
	[ReadOnly] public NativeArray<Vector3> unitPositions;
	[ReadOnly] public NativeArray<float> allUnitsSpeeds;
	public NativeArray<Vector3> currentVelocities;

	public NativeArray<Vector3> nouvellesDirections;
	public NativeArray<Vector3> nouvellesPositions;
	public NativeArray<float> nouvellesVitesses;

	public Vector3 flockPosition;
	public Vector3 limitesNage;
	public Vector3 playerPosition;
	public Vector3 randomDirection;
	public float cohesionDistance;
	public float aligementDistance;
	public float avoidanceDistance;
	public float obstacleDistance;
	public float cohesionWeight;
	public float aligementWeight;
	public float avoidanceWeight;
	public float boundsWeight;
	public float obstacleWeight;
	public float angle;
	public float minSpeed;
	public float maxSpeed;
	public float smoothDamp;
	public float deltaTime;
	public float vitesseRotation;
	public float reactionJoueur;

	public void Execute(int index)
	{
		Vector3 position = unitPositions[index];
		Vector3 direction = unitForwardDirections[index];

		Vector3 sommeCohesion = Vector3.zero;
		Vector3 sommeEvitement = Vector3.zero;
		Vector3 sommeAlignement = Vector3.zero;
		float sommeVitesses = 0f;
		int nbCohesion = 0;
		int nbEvitement = 0;
		int nbAlignement = 0;

		for (int i = 0; i < unitPositions.Length; i++)
		{
			if (i == index) continue;

			Vector3 voisin = unitPositions[i];
			if (!IsInFOV(direction, position, voisin, angle)) continue;

			float distanceSqr = Vector3.SqrMagnitude(position - voisin);
			if (distanceSqr <= cohesionDistance * cohesionDistance)
			{
				sommeCohesion += voisin;
				sommeVitesses += allUnitsSpeeds[i];
				nbCohesion++;
			}
			if (distanceSqr <= avoidanceDistance * avoidanceDistance)
			{
				sommeEvitement += position - voisin;
				nbEvitement++;
			}
			if (distanceSqr <= aligementDistance * aligementDistance)
			{
				sommeAlignement += unitForwardDirections[i];
				nbAlignement++;
			}
		}

		float speed = allUnitsSpeeds[index];
		if (nbCohesion > 0)
			speed = sommeVitesses / nbCohesion;
		speed = Mathf.Clamp(speed, minSpeed, maxSpeed);

		var cohesionVector = Vector3.zero;
		if (nbCohesion > 0)
			cohesionVector = (sommeCohesion / nbCohesion - position).normalized * cohesionWeight;

		var avoidanceVector = Vector3.zero;
		if (nbEvitement > 0)
			avoidanceVector = (sommeEvitement / nbEvitement).normalized * avoidanceWeight;

		var aligementVector = Vector3.zero;
		if (nbAlignement > 0)
			aligementVector = (sommeAlignement / nbAlignement).normalized * aligementWeight;

		var offsetToCenter = flockPosition - position;
		Vector3 demiTaille = limitesNage * 0.5f;
		var boundsVector = Vector3.zero;
		if (Mathf.Abs(offsetToCenter.x) > demiTaille.x * 0.8f) boundsVector.x = Mathf.Sign(offsetToCenter.x);
		if (Mathf.Abs(offsetToCenter.y) > demiTaille.y * 0.8f) boundsVector.y = Mathf.Sign(offsetToCenter.y);
		if (Mathf.Abs(offsetToCenter.z) > demiTaille.z * 0.8f) boundsVector.z = Mathf.Sign(offsetToCenter.z);
		boundsVector = boundsVector.normalized * boundsWeight;

		var obstacleVector = Vector3.zero;
		var offsetToPlayer = playerPosition - position;
		if (Vector3.SqrMagnitude(offsetToPlayer) <= obstacleDistance * obstacleDistance)
		{
			offsetToPlayer = new Vector3(
				offsetToPlayer.x + (index - unitPositions.Length / 2) / 30,
				offsetToPlayer.y + (index - unitPositions.Length / 2) / 30,
				offsetToPlayer.z + (index - unitPositions.Length / 2) / 30);
			obstacleVector = offsetToPlayer * reactionJoueur;
			if (reactionJoueur != 0f)
				speed *= 3f;
		}
		obstacleVector = obstacleVector.normalized * obstacleWeight;

		Vector3 currentVelocity = currentVelocities[index];
		var moveVector = cohesionVector + avoidanceVector + aligementVector + boundsVector + obstacleVector;
		//moveVector = Vector3.SmoothDamp(unitForwardDirections[index], moveVector, ref currentVelocity, smoothDamp, 100000, deltaTime);
		if (moveVector == Vector3.zero)
			moveVector = direction;
		moveVector = Vector3.RotateTowards(direction, moveVector, vitesseRotation * deltaTime, 0f);
		moveVector = moveVector.normalized * speed;

		Vector3 nouvellePosition = position + moveVector * deltaTime;
		nouvellePosition.x = Mathf.Clamp(nouvellePosition.x, flockPosition.x - demiTaille.x, flockPosition.x + demiTaille.x);
		nouvellePosition.y = Mathf.Clamp(nouvellePosition.y, flockPosition.y - demiTaille.y, flockPosition.y + demiTaille.y);
		nouvellePosition.z = Mathf.Clamp(nouvellePosition.z, flockPosition.z - demiTaille.z, flockPosition.z + demiTaille.z);

		nouvellesPositions[index] = nouvellePosition;
		nouvellesDirections[index] = moveVector.normalized;
		nouvellesVitesses[index] = speed;
		currentVelocities[index] = currentVelocity;
	}

	private bool IsInFOV(Vector3 forward, Vector3 unitPosition, Vector3 targetPosition, float angle)
	{
		return Vector3.Angle(forward, targetPosition - unitPosition) <= angle;
	}

}
