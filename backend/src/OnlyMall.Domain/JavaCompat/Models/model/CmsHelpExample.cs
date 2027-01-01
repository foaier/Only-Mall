namespace OnlyMall.Domain.JavaCompat.Models.model;

public class CmsHelpExample : IMyBatisExample
{
    protected string? orderByClause;
    protected bool distinct;
    (int Page, int Size)? IMyBatisExample.Window { get; set; }
    protected List<Criteria> oredCriteria = new();

    public CmsHelpExample() { oredCriteria = new List<Criteria>(); }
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
        public Criteria andCategoryIdIsNull()
        {
            addCriterion("category_id is null");
            return (Criteria)this;
        }
        public Criteria andCategoryIdIsNotNull()
        {
            addCriterion("category_id is not null");
            return (Criteria)this;
        }
        public Criteria andCategoryIdEqualTo(long? value)
        {
            addCriterion("category_id =", value, "categoryId");
            return (Criteria)this;
        }
        public Criteria andCategoryIdNotEqualTo(long? value)
        {
            addCriterion("category_id <>", value, "categoryId");
            return (Criteria)this;
        }
        public Criteria andCategoryIdGreaterThan(long? value)
        {
            addCriterion("category_id >", value, "categoryId");
            return (Criteria)this;
        }
        public Criteria andCategoryIdGreaterThanOrEqualTo(long? value)
        {
            addCriterion("category_id >=", value, "categoryId");
            return (Criteria)this;
        }
        public Criteria andCategoryIdLessThan(long? value)
        {
            addCriterion("category_id <", value, "categoryId");
            return (Criteria)this;
        }
        public Criteria andCategoryIdLessThanOrEqualTo(long? value)
        {
            addCriterion("category_id <=", value, "categoryId");
            return (Criteria)this;
        }
        public Criteria andCategoryIdIn(List<long?> values)
        {
            addCriterion("category_id in", values, "categoryId");
            return (Criteria)this;
        }
        public Criteria andCategoryIdNotIn(List<long?> values)
        {
            addCriterion("category_id not in", values, "categoryId");
            return (Criteria)this;
        }
        public Criteria andCategoryIdBetween(long? value1, long? value2)
        {
            addCriterion("category_id between", value1, value2, "categoryId");
            return (Criteria)this;
        }
        public Criteria andCategoryIdNotBetween(long? value1, long? value2)
        {
            addCriterion("category_id not between", value1, value2, "categoryId");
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
        public Criteria andTitleIsNull()
        {
            addCriterion("title is null");
            return (Criteria)this;
        }
        public Criteria andTitleIsNotNull()
        {
            addCriterion("title is not null");
            return (Criteria)this;
        }
        public Criteria andTitleEqualTo(string? value)
        {
            addCriterion("title =", value, "title");
            return (Criteria)this;
        }
        public Criteria andTitleNotEqualTo(string? value)
        {
            addCriterion("title <>", value, "title");
            return (Criteria)this;
        }
        public Criteria andTitleGreaterThan(string? value)
        {
            addCriterion("title >", value, "title");
            return (Criteria)this;
        }
        public Criteria andTitleGreaterThanOrEqualTo(string? value)
        {
            addCriterion("title >=", value, "title");
            return (Criteria)this;
        }
        public Criteria andTitleLessThan(string? value)
        {
            addCriterion("title <", value, "title");
            return (Criteria)this;
        }
        public Criteria andTitleLessThanOrEqualTo(string? value)
        {
            addCriterion("title <=", value, "title");
            return (Criteria)this;
        }
        public Criteria andTitleLike(string? value)
        {
            addCriterion("title like", value, "title");
            return (Criteria)this;
        }
        public Criteria andTitleNotLike(string? value)
        {
            addCriterion("title not like", value, "title");
            return (Criteria)this;
        }
        public Criteria andTitleIn(List<string?> values)
        {
            addCriterion("title in", values, "title");
            return (Criteria)this;
        }
        public Criteria andTitleNotIn(List<string?> values)
        {
            addCriterion("title not in", values, "title");
            return (Criteria)this;
        }
        public Criteria andTitleBetween(string? value1, string? value2)
        {
            addCriterion("title between", value1, value2, "title");
            return (Criteria)this;
        }
        public Criteria andTitleNotBetween(string? value1, string? value2)
        {
            addCriterion("title not between", value1, value2, "title");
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
        public Criteria andCreateTimeIsNull()
        {
            addCriterion("create_time is null");
            return (Criteria)this;
        }
        public Criteria andCreateTimeIsNotNull()
        {
            addCriterion("create_time is not null");
            return (Criteria)this;
        }
        public Criteria andCreateTimeEqualTo(DateTime? value)
        {
            addCriterion("create_time =", value, "createTime");
            return (Criteria)this;
        }
        public Criteria andCreateTimeNotEqualTo(DateTime? value)
        {
            addCriterion("create_time <>", value, "createTime");
            return (Criteria)this;
        }
        public Criteria andCreateTimeGreaterThan(DateTime? value)
        {
            addCriterion("create_time >", value, "createTime");
            return (Criteria)this;
        }
        public Criteria andCreateTimeGreaterThanOrEqualTo(DateTime? value)
        {
            addCriterion("create_time >=", value, "createTime");
            return (Criteria)this;
        }
        public Criteria andCreateTimeLessThan(DateTime? value)
        {
            addCriterion("create_time <", value, "createTime");
            return (Criteria)this;
        }
        public Criteria andCreateTimeLessThanOrEqualTo(DateTime? value)
        {
            addCriterion("create_time <=", value, "createTime");
            return (Criteria)this;
        }
        public Criteria andCreateTimeIn(List<DateTime?> values)
        {
            addCriterion("create_time in", values, "createTime");
            return (Criteria)this;
        }
        public Criteria andCreateTimeNotIn(List<DateTime?> values)
        {
            addCriterion("create_time not in", values, "createTime");
            return (Criteria)this;
        }
        public Criteria andCreateTimeBetween(DateTime? value1, DateTime? value2)
        {
            addCriterion("create_time between", value1, value2, "createTime");
            return (Criteria)this;
        }
        public Criteria andCreateTimeNotBetween(DateTime? value1, DateTime? value2)
        {
            addCriterion("create_time not between", value1, value2, "createTime");
            return (Criteria)this;
        }
        public Criteria andReadCountIsNull()
        {
            addCriterion("read_count is null");
            return (Criteria)this;
        }
        public Criteria andReadCountIsNotNull()
        {
            addCriterion("read_count is not null");
            return (Criteria)this;
        }
        public Criteria andReadCountEqualTo(int? value)
        {
            addCriterion("read_count =", value, "readCount");
            return (Criteria)this;
        }
        public Criteria andReadCountNotEqualTo(int? value)
        {
            addCriterion("read_count <>", value, "readCount");
            return (Criteria)this;
        }
        public Criteria andReadCountGreaterThan(int? value)
        {
            addCriterion("read_count >", value, "readCount");
            return (Criteria)this;
        }
        public Criteria andReadCountGreaterThanOrEqualTo(int? value)
        {
            addCriterion("read_count >=", value, "readCount");
            return (Criteria)this;
        }
        public Criteria andReadCountLessThan(int? value)
        {
            addCriterion("read_count <", value, "readCount");
            return (Criteria)this;
        }
        public Criteria andReadCountLessThanOrEqualTo(int? value)
        {
            addCriterion("read_count <=", value, "readCount");
            return (Criteria)this;
        }
        public Criteria andReadCountIn(List<int?> values)
        {
            addCriterion("read_count in", values, "readCount");
            return (Criteria)this;
        }
        public Criteria andReadCountNotIn(List<int?> values)
        {
            addCriterion("read_count not in", values, "readCount");
            return (Criteria)this;
        }
        public Criteria andReadCountBetween(int? value1, int? value2)
        {
            addCriterion("read_count between", value1, value2, "readCount");
            return (Criteria)this;
        }
        public Criteria andReadCountNotBetween(int? value1, int? value2)
        {
            addCriterion("read_count not between", value1, value2, "readCount");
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
