/*using Oculus.Interaction.Surfaces;
using UnityEngine;
 
namespace Oculus.Interaction
{
    public class CustomRayInteractor : PointerInteractor<CustomRayInteractor, CustomRayInteractable>
    {
        [Tooltip("A selector indicating when the Interactor should select or unselect the best available interactable.")]
        [SerializeField, Interface(typeof(ISelector))]
        private UnityEngine.Object _selector;
 
        [Tooltip("The origin of the ray.")]
        [SerializeField]
        private Transform _rayOrigin;
 
        [Tooltip("The maximum length of the ray.")]
        [SerializeField]
        private float _maxRayLength = 5f;
 
        [SerializeField]
        [Tooltip("(Meters, World) The threshold below which distances to a surface " +
                 "are treated as equal for the purposes of ranking.")]
        private float _equalDistanceThreshold = 0.001f;
 
        private RayCandidateProperties _rayCandidateProperties = null;
 
        private IMovement _movement;
        private SurfaceHit _movedHit;
        private Pose _movementHitDelta = Pose.identity;
 
        public Vector3 Origin { get; protected set; }
        public Quaternion Rotation { get; protected set; }
        public Vector3 Forward { get; protected set; }
        public Vector3 End { get; set; }
        public float MaxRayLength
        {
            get => _maxRayLength;
            set => _maxRayLength = value;
        }
 
        public SurfaceHit? CollisionInfo { get; protected set; }
        public Ray Ray { get; protected set; }
 
        protected override void Awake()
        {
            base.Awake();
            Selector = _selector as ISelector;
            _nativeId = 0x52617949746f7220;
        }
 
        protected override void Start()
        {
            base.Start();
            this.AssertField(Selector, nameof(Selector));
            this.AssertField(_rayOrigin, nameof(_rayOrigin));
        }
 
        protected override void DoPreprocess()
        {
            var rayTransform = _rayOrigin.transform;
            Origin = rayTransform.position;
            Rotation = rayTransform.rotation;
            Forward = rayTransform.forward;
            End = Origin + MaxRayLength * Forward;
            Ray = new Ray(Origin, Forward);
        }
 
        public class RayCandidateProperties : ICandidatePosition
        {
            public CustomRayInteractable ClosestInteractable { get; }
            public Vector3 CandidatePosition { get; }
 
            public RayCandidateProperties(CustomRayInteractable closestInteractable, Vector3 candidatePosition)
            {
                ClosestInteractable = closestInteractable;
                CandidatePosition = candidatePosition;
            }
        }
 
        public override object CandidateProperties => _rayCandidateProperties;
 
        protected override CustomRayInteractable ComputeCandidate()
        {
            CollisionInfo = null;
 
            CustomRayInteractable closestInteractable = null;
            float closestDist = float.MaxValue;
            Vector3 candidatePosition = Vector3.zero;
            var interactables = CustomRayInteractable.Registry.List(this);
 
            foreach (CustomRayInteractable interactable in interactables)
            {
                if (interactable.Raycast(Ray, out SurfaceHit hit, MaxRayLength, false))
                {
                    bool equal = Mathf.Abs(hit.Distance - closestDist) < _equalDistanceThreshold;
                    if ((!equal && hit.Distance < closestDist) ||
                        (equal && ComputeCandidateTiebreaker(interactable, closestInteractable) > 0))
                    {
                        closestDist = hit.Distance;
                        closestInteractable = interactable;
                        CollisionInfo = hit;
                        candidatePosition = hit.Point;
                    }
                }
            }
 
            float rayDist = (closestInteractable != null ? closestDist : MaxRayLength);
            End = Origin + rayDist * Forward;
 
            _rayCandidateProperties = new RayCandidateProperties(closestInteractable, candidatePosition);
 
            return closestInteractable;
        }
 
        protected override int ComputeCandidateTiebreaker(CustomRayInteractable a, CustomRayInteractable b)
        {
            int result = base.ComputeCandidateTiebreaker(a, b);
            if (result != 0)
            {
                return result;
            }
 
            return a.TiebreakerScore.CompareTo(b.TiebreakerScore);
        }
 
        protected override void InteractableSelected(CustomRayInteractable interactable)
        {
            if (interactable != null)
            {
                ElementMovement em = interactable.GetComponent<ElementMovement>();
                if (em != null && em.esInteractuable)
                {
                    _movedHit = CollisionInfo.Value;
 
                    Pose hitPose = new Pose(_movedHit.Point, Quaternion.LookRotation(_movedHit.Normal));
                    Pose backHitPose = new Pose(_movedHit.Point, Quaternion.LookRotation(-_movedHit.Normal));
 
                    _movement = interactable.GenerateMovement(_rayOrigin.GetPose(), backHitPose);
                    if (_movement != null)
                    {
                        _movementHitDelta = PoseUtils.Delta(_movement.Pose, hitPose);
                    }
 
                    base.InteractableSelected(interactable);
                    return;
                }
            }
 
            _movement = null;
        }
 
        protected override void InteractableUnselected(CustomRayInteractable interactable)
        {
            if (_movement != null)
            {
                _movement.StopAndSetPose(_movement.Pose);
            }
            base.InteractableUnselected(interactable);
            _movement = null;
        }
 
        protected override void DoSelectUpdate()
        {
            CustomRayInteractable interactable = _selectedInteractable;
 
            if (_movement != null)
            {
                _movement.UpdateTarget(_rayOrigin.GetPose());
                _movement.Tick();
                Pose hitPoint = PoseUtils.Multiply(_movement.Pose, _movementHitDelta);
                _movedHit.Point = hitPoint.position;
                _movedHit.Normal = hitPoint.forward;
                CollisionInfo = _movedHit;
                End = _movedHit.Point;
                return;
            }
 
            CollisionInfo = null;
            if (interactable != null &&
                interactable.Raycast(Ray, out SurfaceHit hit, MaxRayLength, true))
            {
                End = hit.Point;
                CollisionInfo = hit;
            }
            else
            {
                End = Origin + MaxRayLength * Forward;
            }
        }
 
        protected override Pose ComputePointerPose()
        {
            if (_movement != null)
            {
                return _movement.Pose;
            }
 
            if (CollisionInfo != null)
            {
                Vector3 position = CollisionInfo.Value.Point;
                Quaternion rotation = Quaternion.LookRotation(CollisionInfo.Value.Normal);
                return new Pose(position, rotation);
            }
            return Pose.identity;
        }
 
        #region Inject
        public void InjectAllRayInteractor(ISelector selector, Transform rayOrigin)
        {
            InjectSelector(selector);
            InjectRayOrigin(rayOrigin);
        }
 
        public void InjectSelector(ISelector selector)
        {
            _selector = selector as UnityEngine.Object;
            Selector = selector;
        }
 
        public void InjectRayOrigin(Transform rayOrigin)
        {
            _rayOrigin = rayOrigin;
        }
 
        public void InjectOptionalEqualDistanceThreshold(float equalDistanceThreshold)
        {
            _equalDistanceThreshold = equalDistanceThreshold;
        }
        #endregion
    }
}*/