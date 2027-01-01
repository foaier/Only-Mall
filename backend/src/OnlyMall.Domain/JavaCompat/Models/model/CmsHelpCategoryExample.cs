namespace OnlyMall.Domain.JavaCompat.Models.model;

public class CmsHelpCategoryExample : IMyBatisExample
{
    protected string? orderByClause;
    protected bool distinct;
    (int Page, int Size)? IMyBatisExample.Window { get; set; }
    protected List<Criteria> oredCriteria = new();

    public CmsHelpCategoryExample() { oredCriteria = new List<Criteria>(); }
    public void setOrderByClause(string? orderByClause) => this.orderByClause = orderByClause;
    public string? getOrderByClause() => orderByClause;
    public void setDistinct(bool distinct) => this.distinct = distinct;
    public bool isDistinct() => distinct;
    public List<Criteria> getOredCriteria() => oredCriteria;
    public IEnumerable<IMyBatisCriteria> getCriterionGroups() => oredCriteria;
    public void or(Criteria criteria) => oredCriteria.Add(criteria);
    public Criteria or() { var criteria = createCriteriaInternal(); oredCriteria.Add(criteria); return criteria; }
    public Criteria createCriteria() { var criteria = createCriteriaInternal(); if (oredCriteria.Count == 0) oredCriteria.Add(criteria); return criteria; }
    protected Criteria createCriteriaInternal() => new();
    public void clear() { oredCriteria.Clear(); orderByClause = null; distinct = false; ((IMyBatisExample)this).Window = null; }

    public abstract class GeneratedCriteria : IMyBatisCriteria
    {
        protected List<Criterion> criteria = new();
        protected GeneratedCriteria() { criteria = new List<Criterion>(); }
        public bool isValid() => criteria.Count > 0;
        public List<Criterion> getAllCriteria() => criteria;
        public List<Criterion> getCriteria() => criteria;
        public IEnumerable<IMyBatisCriterion> getCriterionList() => criteria;
        protected void addCriterion(string? condition)
        {
            if (condition is null) throw new InvalidOperationException("Value for condition cannot be null");
            criteria.Add(new Criterion(condition));
        }
        protected void addCriterion(string? condition, object? value, string? property)
        {
            if (value is null) throw new InvalidOperationException($"Value for {property ?? "null"} cannot be null");
            criteria.Add(new Criterion(condition!, value));
        }
        protected void addCriterion(string? condition, object? value1, object? value2, string? property)
        {
            if (value1 is null || value2 is null) throw new InvalidOperationException($"Between values for {property ?? "null"} cannot be null");
            criteria.Add(new Criterion(condition!, value1, value2));
        }
        public Criteria andIdIsNull()
        {
            addCriterion("id is null");
            return (Criteria)this;
        }
        public Criteria andIdIsNotNull()
        {
            addCriterion("id is not null");
            return (Criteria)this;
        }
        public Criteria andIdEqualTo(long? value)
        {
            addCriterion("id =", value, "id");
            return (Criteria)this;
        }
        public Criteria andIdNotEqualTo(long? value)
        {
            addCriterion("id <>", value, "id");
            return (Criteria)this;
        }
        public Criteria andIdGreaterThan(long? value)
        {
            addCriterion("id >", value, "id");
            return (Criteria)this;
        }
        public Criteria andIdGreaterThanOrEqualTo(long? value)
        {
            addCriterion("id >=", value, "id");
            return (Criteria)this;
        }
        public Criteria andIdLessThan(long? value)
        {
            addCriterion("id <", value, "id");
            return (Criteria)this;
        }
        public Criteria andIdLessThanOrEqualTo(long? value)
        {
            addCriterion("id <=", value, "id");
            return (Criteria)this;
        }
        public Criteria andIdIn(List<long?> values)
        {
            addCriterion("id in", values, "id");
            return (Criteria)this;
        }
        public Criteria andIdNotIn(List<long?> values)
        {
            addCriterion("id not in", values, "id");
            return (Criteria)this;
        }
        public Criteria andIdBetween(long? value1, long? value2)
        {
            addCriterion("id between", value1, value2, "id");
            return (Criteria)this;
        }
        public Criteria andIdNotBetween(long? value1, long? value2)
        {
            addCriterion("id not between", value1, value2, "id");
            return (Criteria)this;
        }
        public Criteria andNameIsNull()
        {
            addCriterion("name is null");
            return (Criteria)this;
        }
        public Criteria andNameIsNotNull()
        {
            addCriterion("name is not null");
            return (Criteria)this;
        }
        public Criteria andNameEqualTo(string? value)
        {
            addCriterion("name =", value, "name");
            return (Criteria)this;
        }
        public Criteria andNameNotEqualTo(string? value)
        {
            addCriterion("name <>", value, "name");
            return (Criteria)this;
        }
        public Criteria andNameGreaterThan(string? value)
        {
            addCriterion("name >", value, "name");
            return (Criteria)this;
        }
        public Criteria andNameGreaterThanOrEqualTo(string? value)
        {
            addCriterion("name >=", value, "name");
            return (Criteria)this;
        }
        public Criteria andNameLessThan(string? value)
        {
            addCriterion("name <", value, "name");
            return (Criteria)this;
        }
        public Criteria andNameLessThanOrEqualTo(string? value)
        {
            addCriterion("name <=", value, "name");
            return (Criteria)this;
        }
        public Criteria andNameLike(string? value)
        {
            addCriterion("name like", value, "name");
            return (Criteria)this;
        }
        public Criteria andNameNotLike(string? value)
        {
            addCriterion("name not like", value, "name");
            return (Criteria)this;
        }
        public Criteria andNameIn(List<string?> values)
        {
            addCriterion("name in", values, "name");
            return (Criteria)this;
        }
        public Criteria andNameNotIn(List<string?> values)
        {
            addCriterion("name not in", values, "name");
            return (Criteria)this;
        }
        public Criteria andNameBetween(string? value1, string? value2)
        {
            addCriterion("name between", value1, value2, "name");
            return (Criteria)this;
        }
        public Criteria andNameNotBetween(string? value1, string? value2)
        {
            addCriterion("name not between", value1, value2, "name");
            return (Criteria)this;
        }
        public Criteria andIconIsNull()
        {
            addCriterion("icon is null");
            return (Criteria)this;
        }
        public Criteria andIconIsNotNull()
        {
            addCriterion("icon is not null");
            return (Criteria)this;
        }
        public Criteria andIconEqualTo(string? value)
        {
            addCriterion("icon =", value, "icon");
            return (Criteria)this;
        }
        public Criteria andIconNotEqualTo(string? value)
        {
            addCriterion("icon <>", value, "icon");
            return (Criteria)this;
        }
        public Criteria andIconGreaterThan(string? value)
        {
            addCriterion("icon >", value, "icon");
            return (Criteria)this;
        }
        public Criteria andIconGreaterThanOrEqualTo(string? value)
        {
            addCriterion("icon >=", value, "icon");
            return (Criteria)this;
        }
        public Criteria andIconLessThan(string? value)
        {
            addCriterion("icon <", value, "icon");
            return (Criteria)this;
        }
        public Criteria andIconLessThanOrEqualTo(string? value)
        {
            addCriterion("icon <=", value, "icon");
            return (Criteria)this;
        }
        public Criteria andIconLike(string? value)
        {
            addCriterion("icon like", value, "icon");
            return (Criteria)this;
        }
        public Criteria andIconNotLike(string? value)
        {
            addCriterion("icon not like", value, "icon");
            return (Criteria)this;
        }
        public Criteria andIconIn(List<string?> values)
        {
            addCriterion("icon in", values, "icon");
            return (Criteria)this;
        }
        public Criteria andIconNotIn(List<string?> values)
        {
            addCriterion("icon not in", values, "icon");
            return (Criteria)this;
        }
        public Criteria andIconBetween(string? value1, string? value2)
        {
            addCriterion("icon between", value1, value2, "icon");
            return (Criteria)this;
        }
        public Criteria andIconNotBetween(string? value1, string? value2)
        {
            addCriterion("icon not between", value1, value2, "icon");
            return (Criteria)this;
        }
        public Criteria andHelpCountIsNull()
        {
            addCriterion("help_count is null");
            return (Criteria)this;
        }
        public Criteria andHelpCountIsNotNull()
        {
            addCriterion("help_count is not null");
            return (Criteria)this;
        }
        public Criteria andHelpCountEqualTo(int? value)
        {
            addCriterion("help_count =", value, "helpCount");
            return (Criteria)this;
        }
        public Criteria andHelpCountNotEqualTo(int? value)
        {
            addCriterion("help_count <>", value, "helpCount");
            return (Criteria)this;
        }
        public Criteria andHelpCountGreaterThan(int? value)
        {
            addCriterion("help_count >", value, "helpCount");
            return (Criteria)this;
        }
        public Criteria andHelpCountGreaterThanOrEqualTo(int? value)
        {
            addCriterion("help_count >=", value, "helpCount");
            return (Criteria)this;
        }
        public Criteria andHelpCountLessThan(int? value)
        {
            addCriterion("help_count <", value, "helpCount");
            return (Criteria)this;
        }
        public Criteria andHelpCountLessThanOrEqualTo(int? value)
        {
            addCriterion("help_count <=", value, "helpCount");
            return (Criteria)this;
        }
        public Criteria andHelpCountIn(List<int?> values)
        {
            addCriterion("help_count in", values, "helpCount");
            return (Criteria)this;
        }
        public Criteria andHelpCountNotIn(List<int?> values)
        {
            addCriterion("help_count not in", values, "helpCount");
            return (Criteria)this;
        }
        public Criteria andHelpCountBetween(int? value1, int? value2)
        {
            addCriterion("help_count between", value1, value2, "helpCount");
            return (Criteria)this;
        }
        public Criteria andHelpCountNotBetween(int? value1, int? value2)
        {
            addCriterion("help_count not between", value1, value2, "helpCount");
            return (Criteria)this;
        }
        public Criteria andShowStatusIsNull()
        {
            addCriterion("show_status is null");
            return (Criteria)this;
        }
        public Criteria andShowStatusIsNotNull()
        {
            addCriterion("show_status is not null");
            return (Criteria)this;
        }
        public Criteria andShowStatusEqualTo(int? value)
        {
            addCriterion("show_status =", value, "showStatus");
            return (Criteria)this;
        }
        public Criteria andShowStatusNotEqualTo(int? value)
        {
            addCriterion("show_status <>", value, "showStatus");
            return (Criteria)this;
        }
        public Criteria andShowStatusGreaterThan(int? value)
        {
            addCriterion("show_status >", value, "showStatus");
            return (Criteria)this;
        }
        public Criteria andShowStatusGreaterThanOrEqualTo(int? value)
        {
            addCriterion("show_status >=", value, "showStatus");
            return (Criteria)this;
        }
        public Criteria andShowStatusLessThan(int? value)
        {
            addCriterion("show_status <", value, "showStatus");
            return (Criteria)this;
        }
        public Criteria andShowStatusLessThanOrEqualTo(int? value)
        {
            addCriterion("show_status <=", value, "showStatus");
            return (Criteria)this;
        }
        public Criteria andShowStatusIn(List<int?> values)
        {
            addCriterion("show_status in", values, "showStatus");
            return (Criteria)this;
        }
        public Criteria andShowStatusNotIn(List<int?> values)
        {
            addCriterion("show_status not in", values, "showStatus");
            return (Criteria)this;
        }
        public Criteria andShowStatusBetween(int? value1, int? value2)
        {
            addCriterion("show_status between", value1, value2, "showStatus");
            return (Criteria)this;
        }
        public Criteria andShowStatusNotBetween(int? value1, int? value2)
        {
            addCriterion("show_status not between", value1, value2, "showStatus");
            return (Criteria)this;
        }
        public Criteria andSortIsNull()
        {
            addCriterion("sort is null");
            return (Criteria)this;
        }
        public Criteria andSortIsNotNull()
        {
            addCriterion("sort is not null");
            return (Criteria)this;
        }
        public Criteria andSortEqualTo(int? value)
        {
            addCriterion("sort =", value, "sort");
            return (Criteria)this;
        }
        public Criteria andSortNotEqualTo(int? value)
        {
            addCriterion("sort <>", value, "sort");
            return (Criteria)this;
        }
        public Criteria andSortGreaterThan(int? value)
        {
            addCriterion("sort >", value, "sort");
            return (Criteria)this;
        }
        public Criteria andSortGreaterThanOrEqualTo(int? value)
        {
            addCriterion("sort >=", value, "sort");
            return (Criteria)this;
        }
        public Criteria andSortLessThan(int? value)
        {
            addCriterion("sort <", value, "sort");
            return (Criteria)this;
        }
        public Criteria andSortLessThanOrEqualTo(int? value)
        {
            addCriterion("sort <=", value, "sort");
            return (Criteria)this;
        }
        public Criteria andSortIn(List<int?> values)
        {
            addCriterion("sort in", values, "sort");
            return (Criteria)this;
        }
        public Criteria andSortNotIn(List<int?> values)
        {
            addCriterion("sort not in", values, "sort");
            return (Criteria)this;
        }
        public Criteria andSortBetween(int? value1, int? value2)
        {
            addCriterion("sort between", value1, value2, "sort");
            return (Criteria)this;
        }
        public Criteria andSortNotBetween(int? value1, int? value2)
        {
            addCriterion("sort not between", value1, value2, "sort");
            return (Criteria)this;
        }
    }

    public class Criteria : GeneratedCriteria
    {
        protected internal Criteria() { }
    }

    public class Criterion : IMyBatisCriterion
    {
        private string condition; private object? value; private object? secondValue;
        private bool noValue; private bool singleValue; private bool betweenValue; private bool listValue; private string? typeHandler;
        public string getCondition() => condition;
        public object? getValue() => value;
        public object? getSecondValue() => secondValue;
        public bool isNoValue() => noValue;
        public bool isSingleValue() => singleValue;
        public bool isBetweenValue() => betweenValue;
        public bool isListValue() => listValue;
        public string? getTypeHandler() => typeHandler;
        protected internal Criterion(string condition) { this.condition = condition; typeHandler = null; noValue = true; }
        protected internal Criterion(string condition, object? value, string? typeHandler) { this.condition = condition; this.value = value; this.typeHandler = typeHandler; if (value is System.Collections.IList and not Array) listValue = true; else singleValue = true; }
        protected internal Criterion(string condition, object? value) : this(condition, value, null) { }
        protected internal Criterion(string condition, object? value, object? secondValue, string? typeHandler) { this.condition = condition; this.value = value; this.secondValue = secondValue; this.typeHandler = typeHandler; betweenValue = true; }
        protected internal Criterion(string condition, object? value, object? secondValue) : this(condition, value, secondValue, null) { }
    }
}
